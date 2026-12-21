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

# Dünya 3 — Kumsal Firarı (81–120)

## Seviye 81 — Banyo kapısının anahtarı derin kovanın dibinde: çocuk kovaya kafa üstü dalacak!

*EN:* The bathroom door key is at the bottom of the deep bucket: the kid is about to dive in headfirst!

- **Dünya / World:** 3 · **Kimlik:** `D3_81_TipaAnahtar` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil D (çamaşır/havlu nişi (sağ duvar arka parçası dışa, raf dolabı + bitki)) · `Banyo_D` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Anahtar suyla yüzdü, kapı kilitlendi: çocuk kovada kaptancılık oynuyor! / *The key floated up and the door is locked: the kid is playing captain in the bucket!*

![Seviye 81 kuşbakışı ve oyun kamerası](gorsel/Sv081.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `suKovasi` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `tipa` → `gider` «Lastik tıpayı derin kovanın dibindeki gidere tak.»<br>1b: `musluk` (dokun/al) «Musluğa dokunup suyu aç: anahtar suyla yüzeye çıkacak!» | dokun `suKovasi`→`yuzdu` ⇒ durum `kilit` | koy `tekne`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `anahtar` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Anahtar yüzdü! Kapıp kumsala kaçacak!» | 2a: `anahtar` → `kapiKilidi` «Yüzen anahtarı al, kapının kilidine tak.» | dokun `kapiKilidi`→`kapali` ⇒ durum `oyna` | koy `tekne`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `suKovasi` hedefine gider; varınca başarı — plan: «Kapı kilitli! Kovadaki suyla oynamaya dönüyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `dalis` | Kovaya kafa üstü daldı: banyo göle döndü, anahtar hâlâ dipte! | Dived into the bucket headfirst: the bathroom is a pond, and the key is still at the bottom! |  |
| `kacti` | Anahtarı kaptı, kapıyı açtı: ıslak mayoyla kumsala koşuyor! | Grabbed the key and opened the door: off to the beach in a wet swimsuit! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,3 | `suKovasi` | SuKaldirma | çocuğun hedefi | -0.15 | 1.20 | 0.29 | görünür (%100) | evet | 244 |
| 1a | `tipa` | SurukleEsya | oyuncu adımı | 0.76 | -0.55 | 0.06 | görünür (%100) | hayır | 88 |
| 1b | `musluk` | DokunEsya | oyuncu adımı | -0.24 | 1.43 | 0.68 | görünür (%100) | evet | 142 |
| 2,2a | `anahtar` | SurukleEsya | çocuğun hedefi | -0.16 | 1.19 | 0.04 | saklı (suKovasi/Govde içinde/altında; açılınca/kaldırılınca görünür) | evet | 69 |
| G | `tekne` | SurukleEsya | gizli çözüm | -1.00 | 1.23 | 0.14 | dolap/çekmece içinde | hayır | 97 |
| →1a | `gider` | Yuva | adımın yeri | -0.15 | 1.20 | 0.04 | görünür (%100) | evet | 81 |
| →2a | `kapiKilidi` | Yuva | adımın yeri | 0.95 | 1.44 | 0.90 | görünür (%100) | evet | 77 |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -1.00 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -1.17 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | 0.30 | 0.20 | 0.01 | görünür (%100) | evet | 342 |

- **Çocuk başlangıcı:** x -0.70, z -1.00; bakış arka (+z) (14°); ilk hedefe açı 0°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 36° yatay / 55° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.7 m (kuş uçuşu 1.7 m)


---

## Seviye 82 — Büyükannenin limonata sebili verandada: çocuk onu kucaklayıp limonata dükkânı açacak!

*EN:* Grandma's lemonade dispenser is on the porch: the kid will hug it and open a lemonade stand!

- **Dünya / World:** 3 · **Kimlik:** `D3_82_LimonataTezgah` · **Tür:** Sirali
- **Oda / Room:** Veranda · şekil A (dikdörtgen temel oda) · `Veranda` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kurdele kesildi, bardak doldu: çocuk limonatasını yudumluyor! / *Ribbon cut, glass filled: the kid is sipping lemonade!*

![Seviye 82 kuşbakışı ve oyun kamerası](gorsel/Sv082.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sebil` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `makas` (dokun/al) «Masadaki makasla sebilin kapağını bağlayan kurdeleyi kes.» | dokun `kurdele`→`kesildi` ⇒ durum `doldur` | koy `gunesSapkasi`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `bardak`→`doldu` ⇒ durum `kes` |
| 2 | `sebil` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kurdele kesildi! Şimdi sebili kucaklamaya gidiyor.» | 2a: `bardak` → `muslukYuvasi` «Boş bardağı sebilin musluğunun altına koy.»<br>2b: `sebil` (dokun/al) «Sebile dokun, limonatayı taşırmadan yeşil çizgiye kadar doldur.» | dokun `bardak`→`doldu` ⇒ durum `ic` | koy `gunesSapkasi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `bardak` hedefine koşar; varınca başarı — plan: «Limonata hazır! Bardağına koşuyor.» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `kes` | `sebil` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Bardak dolu ama kurdeleli kapağı açmak istiyor!» | a: `makas` (dokun/al) «Masadaki makasla sebilin kapağını bağlayan kurdeleyi kes.» | koy `gunesSapkasi`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `kurdele`→`kesildi` ⇒ durum `ic` |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `devirdi` | Sebili kucakladı: limonata verandaya döküldü, arılar vızır vızır! | Hugged the dispenser: lemonade all over the porch, and here come the bees! |  |
| `yapis` | Bardak taştı: veranda yapış yapış limonata gölü! | The glass overflowed: a sticky lemonade lake on the porch! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2b | `sebil` | Etkilesimli | çocuğun hedefi | 0.35 | 0.88 | 1.02 | görünür (%100) | evet | 173 |
| 1a | `makas` | SurukleEsya | oyuncu adımı | 0.09 | 0.56 | 0.77 | görünür (%100) | evet | 110 |
| 2a,3 | `bardak` | SurukleEsya | çocuğun hedefi | -1.50 | 1.20 | 0.13 | görünür (%100) | evet | 59 |
| G | `gunesSapkasi` | SurukleEsya | gizli çözüm | 1.60 | -1.40 | 0.07 | görünür (%100) | hayır | 149 |
| →2a | `muslukYuvasi` | Yuva | adımın yeri | 0.35 | 1.05 | 0.83 | görünür (%100) | evet | 64 |
|  | `saksi` | SurukleEsya | dikkat dağıtıcı / serbest | -2.00 | 2.10 | 0.20 | görünür (%100) | hayır | 97 |

- **Çocuk başlangıcı:** x -2.20, z -1.00; bakış arka-sağ (53°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 26° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.4 m (kuş uçuşu 3.4 m)


---

## Seviye 83 — Hazine bulacağım diye büyükannenin çiçek saksısını kazmaya gidiyor!

*EN:* Hunting for treasure, the kid is about to dig up Grandma's flower pot!

- **Dünya / World:** 3 · **Kimlik:** `D3_83_KumdakiDuduk` · **Tür:** Sirali
- **Oda / Room:** PlajAvlu · şekil A (dikdörtgen temel oda) · `PlajAvlu` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Dedektör bip bip etti, hazine anahtarı bulundu: çocuk korsan oldu! / *The detector beeped and the treasure key was found: the kid is a pirate now!*

![Seviye 83 kuşbakışı ve oyun kamerası](gorsel/Sv083.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `dedektor` (dokun/al) «Oyuncak dedektörü kum tepeciklerinin üstünde gezdir; bip sesi en hızlı olan tepeciğe dokun!» | dokun `tepe3`→`bulundu` ⇒ durum `ver` | koy `oyuncakYengec`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kumdan bir şey çıktı ama çocuk hâlâ saksıya gidiyor!» | 2a: `anahtar` → `cocuk` «Kumdan çıkan hazine anahtarını çocuğa ver.» | koy `anahtar`→`cocuk` ⇒ BAŞARI | koy `oyuncakYengec`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kazdi` | Saksıyı kazdı: begonviller kumda, büyükanne şapkasını tuttu! | Dug up the flower pot: bougainvillea in the sand, Grandma clutching her hat! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `saksi` | SurukleEsya | çocuğun hedefi | 2.00 | 1.40 | 0.16 | görünür (%100) | evet | 79 |
| 1a | `dedektor` | SurukleEsya | oyuncu adımı | 0.42 | -1.57 | 0.11 | görünür (%100) | hayır | 241 |
| 2a | `anahtar` | SurukleEsya | oyuncu adımı | 1.24 | 0.89 | 0.06 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| A | `tepe3` | DedektorNokta | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.24 | 0.89 | 0.09 | görünür (%100) | evet | 137 |
| G | `oyuncakYengec` | SurukleEsya | gizli çözüm | 1.61 | -1.88 | 0.11 | görünür (%100) | hayır | 75 |
|  | `kurek` | SurukleEsya | dikkat dağıtıcı / serbest | 1.73 | 1.74 | 0.01 | görünür (%100) | evet | 90 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | 2.15 | 1.00 | 0.16 | görünür (%100) | evet | 81 |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.50 | -0.61 | 0.09 | görünür (%100) | evet | 207 |
|  | `tepe2` | DedektorNokta | dikkat dağıtıcı / serbest | -0.55 | -1.71 | 0.09 | görünür (%100) | hayır | 293 |
|  | `tepe4` | DedektorNokta | dikkat dağıtıcı / serbest | 0.34 | 1.95 | 0.09 | görünür (%100) | evet | 155 |

- **Çocuk başlangıcı:** x -1.93, z -1.02; bakış arka-sağ (57°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 37° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.9 m (kuş uçuşu 4.5 m)


---

## Seviye 84 — Hamur masasındaki un paketini kapıp tavana savuracak!

*EN:* The kid will grab the flour bag from the baking table and toss it at the ceiling!

- **Dünya / World:** 3 · **Kimlik:** `D3_84_BuyukanneRadyo` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Dondurmacı şarkısı radyoda: çocuk mutfakta dans ediyor! / *The ice cream song is on the radio: the kid is dancing in the kitchen!*

![Seviye 84 kuşbakışı ve oyun kamerası](gorsel/Sv084.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `un` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `radyo` (dokun/al) «Eski radyoya dokun, ibreyi kaydırıp iki ses dalgasını üst üste oturt!» | dokun `radyo`→`frekansTuttu` ⇒ durum `dans` | dokun `radyo`→`gizliFrekans` ⇒ BAŞARI [GİZLİ] |
| 2 | `radyo` hedefine gider; varınca başarı — plan: «Dondurmacı şarkısı! Unu bırakıp radyoya koşuyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `unBulutu` | Un paketini tavana savurdu: mutfak kar yağmış gibi bembeyaz! | Tossed the flour at the ceiling: the kitchen looks like it snowed! |  |
| `cizirti` | CIZZT! Radyo cızırdadı: kedi zıpladı, un paketi devrildi! | KRRSHH! The radio crackled: the cat jumped and the flour bag tipped over! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `un` | SurukleEsya | çocuğun hedefi | 0.45 | -0.25 | 0.87 | görünür (%100) | evet | 129 |
| 1a,2,G | `radyo` | Etkilesimli | gizli çözüm | -0.10 | 1.99 | 1.14 | görünür (%100) | evet | 117 |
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
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | 1.40 | -1.30 | 0.16 | görünür (%100) | hayır | 183 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |
|  | `tahtaKasik` | SurukleEsya | dikkat dağıtıcı / serbest | 0.69 | -0.44 | 0.73 | görünür (%100) | hayır | 113 |

- **Çocuk başlangıcı:** x -1.65, z -0.90; bakış sağ (+x) (72°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 39° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x 1.4, z -1.3)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.2 m (kuş uçuşu 3.2 m)


---

## Seviye 85 — Çocuk sehpaya çarptı: büyükannenin porselen fincan kulesi sallanıyor!

*EN:* The kid bumped the coffee table: Grandma's porcelain cup tower is wobbling!

- **Dünya / World:** 3 · **Kimlik:** `D3_85_FincanKulesi` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kule dengelendi: çocuk kanepede alkışlıyor, tek fincan kırılmadı! / *The tower is balanced: the kid is clapping on the sofa, not a single cup broke!*

![Seviye 85 kuşbakışı ve oyun kamerası](gorsel/Sv085.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `fincanKulesi` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `fincanKulesi` (dokun/al) «Sallanan fincan kulesine dokun; telefonu hafifçe eğerek ya da parmağını kaydırarak yeşil ortada tut!» | dokun `fincanKulesi`→`dengelendi` ⇒ durum `otur` | koy `yastik`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kanepe` hedefine gider; varınca başarı — plan: «Kule sapasağlam! Kanepeye zıplayıp alkışlıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `devrildi` | Şangır şungur! Fincanlar halıya, pasta kreması burnuna! | Crash! Cups on the rug, cake cream on the nose! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `fincanKulesi` | Etkilesimli | çocuğun hedefi | 0.45 | 0.35 | 0.97 | görünür (%100) | evet | 181 |
| 2 | `kanepe` | Yuva | çocuğun hedefi | -0.60 | 1.75 | 0.35 | görünür (%100) | evet | 212 |
| G | `yastik` | SurukleEsya | gizli çözüm | 1.85 | -0.40 | 0.50 | saklı (Koltuk içinde/altında; açılınca/kaldırılınca görünür) | hayır | 158 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.95 | -1.45 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.95 | -1.45 | 0.19 | ölçülmedi | - | - |
|  | `vazo` | SurukleEsya | dikkat dağıtıcı / serbest | 1.90 | -1.45 | 0.68 | görünür (%100) | hayır | 143 |

- **Çocuk başlangıcı:** x -2.05, z -1.00; bakış arka-sağ (62°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 33° yatay / 39° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.1 m (kuş uçuşu 3.1 m)


---

## Seviye 86 — Üst ranzadaki maket yelkenliye tırmanacak: sandalyeyi çoktan dayadı!

*EN:* The kid will climb to the model sailboat on the top bunk: the chair is already in place!

- **Dünya / World:** 3 · **Kimlik:** `D3_86_RanzaYelkenli` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil D (köşesi kesik (arka-sağ köşe 1,4 m pah, panoramik pencere)) · `CocukOdasi_D` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Leğendeki tekne rüzgârla yüzdü: çocuk maketi unutup kaptanlığa başladı! / *The boat in the basin sailed with the wind: the kid forgot the model and became a captain!*

![Seviye 86 kuşbakışı ve oyun kamerası](gorsel/Sv086.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `maket` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `plajCantasi` (dokun/al) «Plaj çantasına dokun, fermuarı boydan boya çekip aç.» | dokun `plajCantasi`→`fermuarAcik` ⇒ durum `ufle` | koy `oyuncakYengec`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `maket` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Çantadan saç kurutma çıktı! Çocuk hâlâ ranzaya tırmanıyor.» | 2a: `sacKurutma` (dokun/al) «Saç kurutmayı leğendeki teknenin yelkenine tut: rüzgârla yüzsün!» | dokun `tekne`→`yuzdu` ⇒ durum `kaptan` | koy `oyuncakYengec`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `legen` hedefine koşar; varınca başarı — plan: «Tekne yüzüyor! Ranzayı bırakıp leğene koşuyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `tirmandi` | Sandalyeden üst ranzaya tırmandı: maket yelkenli direğiyle yere çakıldı! | Climbed from the chair to the top bunk: the model sailboat crashed down mast first! |  |
| `ucti` | Rüzgârı ranzaya tuttun: maket yelkenli yere uçtu, direği çatladı! | You blew at the bunk: the model sailboat flew off and its mast cracked! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `maket` | SurukleEsya | çocuğun hedefi | -1.35 | 1.20 | 1.64 | görünür (%100) | evet | 179 |
| 1a | `plajCantasi` | Etkilesimli | oyuncu adımı | 0.91 | 1.21 | 0.19 | görünür (%100) | hayır | 124 |
| 2a | `sacKurutma` | SurukleEsya | oyuncu adımı | 0.93 | 1.22 | 0.44 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3 | `legen` | SurukleEsya | çocuğun hedefi | 0.55 | -0.55 | 0.14 | görünür (%100) | hayır | 117 |
| A | `tekne` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.73 | -0.59 | 0.08 | görünür (%100) | hayır | 93 |
| G | `oyuncakYengec` | SurukleEsya | gizli çözüm | 1.71 | -0.25 | 0.11 | saklı (sandik/Govde içinde/altında; açılınca/kaldırılınca görünür) | hayır | 65 |
|  | `sandik` | Acilir | dikkat dağıtıcı / serbest | 1.66 | -0.25 | 0.42 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -0.79, z -0.55; bakış arka-sağ (37°); ilk hedefe açı 54°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 22° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.5 m (kuş uçuşu 2.4 m)


---

## Seviye 87 — Büyükannenin yün sepeti açık: çocuk yünleri söküp salonu örümcek ağına çevirecek!

*EN:* Grandma's yarn basket is open: the kid will unravel it and turn the living room into a spider web!

- **Dünya / World:** 3 · **Kimlik:** `D3_87_GunesAynasi` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil B (L tipi (arka-sağ köşe 1,6 × 1,6 m içeri; pencere basamakta)) · `Salon_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Işık halıya düştü, kedi zıpladı: çocuk yünü unutup kediyle ışık kovalıyor! / *Light on the rug, the cat pounced: the kid forgot the yarn and is chasing the light with the cat!*

![Seviye 87 kuşbakışı ve oyun kamerası](gorsel/Sv087.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `yumak` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `isik` (dokun/al) «Önce salonun ışığını kapat: aynadaki güneş lekesi halıda iyice parlasın!» | dokun `isik`→`kapali` ⇒ durum `yun` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `ayna`→`yansidi` ⇒ durum `kovala` |
| 2 | `yumak` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) — plan: «Işık söndü! Ama çocuk hâlâ yün sepetine gidiyor: aynayı çevir!» | 2a: `ayna` (dokun/al) «Güneşin önündeki aynaya dokunup çevir: ışık lekesi halının ortasına düşsün!» | dokun `ayna`→`yansidi` ⇒ durum `kovala` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kedi` hedefine koşar; varınca başarı — plan: «Halıda ışık! Kedi zıpladı, çocuk da peşinde.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yun` | Yünleri söktü: koltuklar, lamba, kedi… her yer rengârenk örümcek ağı! | Unraveled the yarn: armchairs, lamp, cat... a rainbow spider web everywhere! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `yumak` | SurukleEsya | çocuğun hedefi | 1.92 | -0.63 | 0.10 | saklı (CamasirSepeti/Hasir içinde/altında; açılınca/kaldırılınca görünür) | evet | 84 |
| 1a | `isik` | DokunEsya | oyuncu adımı | 2.46 | -1.15 | 1.10 | görünür (%100) | hayır | 52 |
| 2a | `ayna` | IsikYansima | oyuncu adımı | 0.15 | 1.00 | 0.18 | görünür (%100) | hayır | 214 |
| 3 | `kedi` | Hayvan | çocuğun hedefi | -1.30 | -0.40 | 0.16 | görünür (%100) | hayır | 244 |
| G | `top` | SurukleEsya | gizli çözüm | -1.50 | 0.90 | 0.08 | görünür (%100) | hayır | 62 |

- **Çocuk başlangıcı:** x -1.60, z -1.30; bakış sağ (+x) (79°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 56° yatay / 42° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.3, z -0.4)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.6 m (kuş uçuşu 4.6 m)


---

## Seviye 88 — Final! İlk gün şenliği: çocuk dondurmacıya kaçacak, saksıları kazacak, hamağa tırmanacak!

*EN:* Finale! First-day party: the kid will run after the ice cream truck, dig up the pots and climb the hammock!

- **Dünya / World:** 3 · **Kimlik:** `D3_88_IlkGunFinal` · **Tür:** Zincirleme
- **Oda / Room:** Veranda · şekil B (sağ duvarda ahşap bahçe kapısı (kapalı) ve çardağın üstünde hasır örtü) · `Veranda_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 50 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~20 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kapı kilitli, kürek bulundu, radyoda dondurmacı şarkısı: yazlığın ilk günü kutlandı! / *Door locked, shovel found, ice cream song on the radio: the first summer day is celebrated!*

![Seviye 88 kuşbakışı ve oyun kamerası](gorsel/Sv088.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `anahtar` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `tipa` → `gider` «Tıpayı kovanın giderine tak.»<br>1b: `musluk` (dokun/al) «Musluğu aç: anahtar yüzsün.»<br>1c: `anahtar` → `kapiKilidi` «Yüzen anahtarla veranda kapısını kilitle.» | dokun `kapiKilidi`→`kapali` ⇒ durum `kazi` | koy `firilak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `tepe3` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kapı kilitli! Şimdi kürek arıyor: yoksa saksıları elleriyle kazacak!» | 2a: `dedektor` (dokun/al) «Dedektörü tepeciklerde gezdir, kumdaki küreği bul.»<br>2b: `kurek` → `cocuk` «Küreği çocuğa ver.» | koy `kurek`→`cocuk` ⇒ durum `muzik` | koy `firilak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `hamak` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kürek tamam! Son plan: hamağın iplerine tırmanmak!» | 3a: `radyo` (dokun/al) «Radyoda dondurmacı şarkısını yakala: iki dalgayı üst üste oturt.» | dokun `radyo`→`frekansTuttu` ⇒ durum `dans` | koy `firilak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `radyo` hedefine gider; varınca başarı — plan: «Dondurmacı şarkısı! Verandada şenlik dansı.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kacti` | Anahtarı kaptı: pijamayla dondurmacının peşinden sokağa! | Grabbed the key: off down the street after the ice cream truck in pajamas! |  |
| `kazdi` | Kumu elleriyle kazdı: veranda kum tepesine döndü! | Dug the sand with bare hands: the porch is a sand dune! |  |
| `hamak` | Hamağın ipine tırmandı: hamak döndü, çocuk kum kovasına gömüldü! | Climbed the hammock rope: the hammock flipped and the kid landed in the sand bucket! |  |
| `cizirti` | Radyo cızırdadı: çocuk korkup hamaktan kum havuzuna yuvarlandı! | The radio crackled: the kid got scared and rolled off the hammock into the sand! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1c | `anahtar` | SurukleEsya | çocuğun hedefi | -0.01 | 2.09 | 0.08 | saklı (suKovasi/Govde içinde/altında; açılınca/kaldırılınca görünür) | evet | 45 |
| 1a | `tipa` | SurukleEsya | oyuncu adımı | 0.90 | -0.50 | 0.10 | görünür (%100) | hayır | 62 |
| 1b | `musluk` | DokunEsya | oyuncu adımı | -0.09 | 2.43 | 0.70 | görünür (%100) | evet | 87 |
| 2 | `tepe3` | DedektorNokta | çocuğun hedefi | 1.74 | -0.00 | 0.09 | görünür (%100) | hayır | 140 |
| 2a | `dedektor` | SurukleEsya | oyuncu adımı | -1.83 | -0.63 | 0.15 | görünür (%100) | evet | 295 |
| 2b | `kurek` | SurukleEsya | oyuncu adımı | -0.42 | -0.56 | 0.10 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3 | `hamak` | Yuva | çocuğun hedefi | 2.00 | 1.27 | 0.70 | görünür (%100) | hayır | 126 |
| 3a,4 | `radyo` | Etkilesimli | çocuğun hedefi | 0.75 | 0.94 | 0.95 | görünür (%100) | hayır | 117 |
| G | `firilak` | SurukleEsya | gizli çözüm | -2.15 | 2.21 | 0.18 | görünür (%100) | hayır | 84 |
| →1a | `gider` | Yuva | adımın yeri | 0.00 | 2.10 | 0.07 | görünür (%100) | evet | 54 |
| →1c | `kapiKilidi` | Yuva | adımın yeri | -0.82 | 2.44 | 0.95 | görünür (%100) | evet | 57 |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.59 | 0.09 | 0.13 | görünür (%100) | evet | 184 |
|  | `tepe2` | DedektorNokta | dikkat dağıtıcı / serbest | -0.41 | -0.56 | 0.13 | görünür (%100) | hayır | 246 |

- **Çocuk başlangıcı:** x -2.20, z -1.00; bakış arka-sağ (35°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 23° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.9 m (kuş uçuşu 5.2 m)


---

## Seviye 89 — Deniz yıldızı dar borunun dibine düştü: çocuk almak için çite tırmanacak!

*EN:* A starfish fell to the bottom of the narrow pipe: the kid will climb the fence to get it!

- **Dünya / World:** 3 · **Kimlik:** `D3_89_DarBoruYildiz` · **Tür:** Sirali
- **Oda / Room:** PlajAvlu · şekil A (dikdörtgen temel oda) · `PlajAvlu` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Su doldu, deniz yıldızı fışkırdı: çocuk onu kumda yürütüyor! / *The water rose and the starfish popped out: the kid is walking it across the sand!*

![Seviye 89 kuşbakışı ve oyun kamerası](gorsel/Sv089.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `darBoru` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `tipa` → `gider` «Lastik tıpayı borunun dibindeki tahliye ağzına tak.»<br>1b: `hortum` (dokun/al) «Hortumu dar boruya tut: su dolsun, deniz yıldızı yüzsün!» | dokun `darBoru`→`yuzdu` ⇒ durum `yildiz` | koy `kova`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `yildiz` hedefine koşar; varınca başarı — plan: «Deniz yıldızı fışkırdı! Kapmaya koşuyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `cit` | Çite tırmandı: çizgili tahtalar devrildi, kova kafasına geçti! | Climbed the fence: the striped boards fell and the bucket landed on the kid's head! |  |
| `islak` | Hortumu çite tuttun: su çocuğun ayakkabılarına, kum çamur oldu! | You sprayed the fence: the kid's shoes are soaked and the sand is mud! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `darBoru` | SuKaldirma | çocuğun hedefi | 1.00 | 1.60 | 0.35 | görünür (%100) | evet | 187 |
| 1a | `tipa` | SurukleEsya | oyuncu adımı | -1.39 | -0.50 | 0.06 | görünür (%100) | evet | 89 |
| 1b | `hortum` | AkisKonisi | oyuncu adımı | -0.92 | 0.61 | 0.19 | görünür (%100) | evet | 688 |
| 2 | `yildiz` | SurukleEsya | çocuğun hedefi | 1.00 | 1.60 | 0.06 | görünür (%67) | evet | 39 |
| G | `kova` | SurukleEsya | gizli çözüm | 1.55 | -1.70 | 0.20 | görünür (%100) | hayır | 91 |
| →1a | `gider` | Yuva | adımın yeri | 1.00 | 1.44 | 0.04 | görünür (%100) | evet | 53 |

- **Çocuk başlangıcı:** x -2.20, z -1.00; bakış arka-sağ (50°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 26° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.7 m (kuş uçuşu 3.7 m)


---

## Seviye 90 — Bonus! Çocuk hamaktan yazlık meyvelerini fırlatıyor: hepsini sepetle yakala!

*EN:* Bonus! The kid is throwing summer fruit from the hammock: catch it all with the basket!

- **Dünya / World:** 3 · **Kimlik:** `D3_90_MeyveBonus` · **Tür:** Sirali · Bonus
- **Oda / Room:** Veranda · şekil A (dikdörtgen temel oda) · `Veranda` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~4 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Beşi de sepette: veranda tertemiz, büyükanne meyve salatası yapıyor! / *All five in the basket: the porch is spotless and Grandma is making fruit salad!*

![Seviye 90 kuşbakışı ve oyun kamerası](gorsel/Sv090.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `sepet` (dokun/al) «Hasır sepeti parmağınla kaydır, fırlatılan meyveleri ve kavanozu havada yakala!» | dokun `sepet`→`hepsiTutuldu` ⇒ BAŞARI | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `dustu` | Çat! Reçel kavanozu güverteye düştü: veranda vişne reçeli! | Crack! The jam jar hit the deck: cherry jam all over the porch! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a | `sepet` | SepetYakala | oyuncu adımı | 0.00 | -0.20 | 0.25 | görünür (%100) | evet | 295 |
|  | `bardak` | SurukleEsya | dikkat dağıtıcı / serbest | -1.15 | 1.80 | 0.91 | görünür (%100) | hayır | 56 |
|  | `denizKabugu` | SurukleEsya | dikkat dağıtıcı / serbest | -0.21 | 1.81 | 0.84 | görünür (%100) | evet | 43 |
|  | `elma` | SurukleEsya | dikkat dağıtıcı / serbest | -0.67 | 1.16 | 1.98 | görünür (%100) | evet | 43 |
|  | `kurabiye` | SurukleEsya | dikkat dağıtıcı / serbest | 0.09 | 1.86 | 0.83 | görünür (%100) | evet | 52 |
|  | `recel` | SurukleEsya | dikkat dağıtıcı / serbest | -0.01 | 1.48 | 0.14 | görünür (%100) | evet | 96 |
|  | `saksi` | SurukleEsya | dikkat dağıtıcı / serbest | 2.00 | -1.60 | 0.16 | görünür (%100) | hayır | 98 |

- **Çocuk başlangıcı:** x -0.60, z 1.80; bakış ön-sağ (118°); ilk hedefe açı -1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 34° yatay / 26° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 91 — Bahçe kapısının anahtarı şeffaf kumbaranın içinde: çocuk kumbarayı yere çalıp kıracak!

*EN:* The garden door key is inside the clear piggy bank: the kid will smash it on the floor!

- **Dünya / World:** 3 · **Kimlik:** `D3_91_KumbaraLabirent` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil B (L tipi (arka-sağ köşe 1,2 × 1,2 m içeri)) · `CocukOdasi_B` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Anahtar labirentten çıktı, kapı kilitlendi: kumbara sapasağlam, çocuk küplerle oynuyor! / *The key is out of the maze and the door is locked: the piggy bank is safe, the kid is playing with blocks!*

![Seviye 91 kuşbakışı ve oyun kamerası](gorsel/Sv091.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kumbara` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `kumbara` (dokun/al) «Kumbaraya dokun; telefonu eğerek ya da parmağını kaydırarak anahtarı labirentten deliğe düşür!» | dokun `kumbara`→`labirentBitti` ⇒ durum `kilit` | koy `kup`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `anahtar` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Anahtar çıktı! Kapıp bahçeye kaçacak!» | 2a: `anahtar` → `kapiKilidi` «Anahtarı kapının kilidine tak.» | dokun `kapiKilidi`→`kapali` ⇒ durum `oyna` | koy `kup`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kup` hedefine gider; varınca başarı — plan: «Kapı kilitli! Küplerine dönüyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kirdi` | Kumbarayı yere çaldı: şangır! Bozuk para yağmuru, anahtar halının altına! | Smashed the piggy bank on the floor: crash! A shower of coins, and the key slid under the rug! |  |
| `kacti` | Anahtarı kaptı: pijamayla bahçeye, oradan kumsala! | Grabbed the key: off to the garden in pajamas, then to the beach! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `kumbara` | Etkilesimli | çocuğun hedefi | 0.75 | 0.46 | 0.58 | görünür (%100) | evet | 94 |
| 2,2a | `anahtar` | SurukleEsya | çocuğun hedefi | 0.74 | 0.46 | 0.51 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3,G | `kup` | SurukleEsya | gizli çözüm | 1.40 | -0.60 | 0.09 | görünür (%100) | hayır | 89 |
| →2a | `kapiKilidi` | Yuva | adımın yeri | -0.20 | 1.94 | 0.90 | görünür (%56) | evet | 68 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.75 | 0.45 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.75 | 0.45 | 0.19 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.40, z -0.68; bakış arka-sağ (62°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 37° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.8 m (kuş uçuşu 2.7 m)


---

## Seviye 92 — Büyükannenin dört hediye kutusu: çocuk hepsini yırtıp açacak! Sandığın anahtarı birinin içinde.

*EN:* Grandma's four gift boxes: the kid will rip them all open! The chest key is inside one of them.

- **Dünya / World:** 3 · **Kimlik:** `D3_92_DortHediye` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Dedektör bip etti, anahtar bulundu, sandık açıldı: hediyeler güvende! / *The detector beeped, the key was found and the chest is open: the presents are safe!*

![Seviye 92 kuşbakışı ve oyun kamerası](gorsel/Sv092.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kutu2` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `dedektor` (dokun/al) «Dedektörü dört kutunun üstünde gezdir; en hızlı bip sesi gelen kutuya dokun!» | dokun `kutu3`→`bulundu` ⇒ durum `sandik` | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kutu2` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Anahtar bulundu ama çocuk hâlâ kutuları yırtmak istiyor!» | 2a: `anahtar` → `sandikKilit` «Anahtarı oyuncak sandığının kilidine tak: hediyeler sandıktan çıksın.» | dokun `oyuncakKutusu`→`acik` ⇒ durum `hediye` | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `oyuncakKutusu` hedefine koşar; varınca başarı — plan: «Sandık açıldı! Hediyesine koşuyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yirtti` | Kutuları yırttı: BOİNG BOİNG! Palyaçolar fırladı, hediye kâğıtları her yerde! | Ripped the boxes open: BOING BOING! Clowns popped out, wrapping paper everywhere! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `kutu2` | DedektorNokta | çocuğun hedefi | 0.09 | 1.02 | 0.13 | görünür (%100) | evet | 82 |
| 1a | `dedektor` | SurukleEsya | oyuncu adımı | -1.33 | -0.73 | 0.11 | görünür (%100) | evet | 285 |
| 2a | `anahtar` | SurukleEsya | oyuncu adımı | 1.29 | 0.39 | 0.11 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3 | `oyuncakKutusu` | DokunEsya | çocuğun hedefi | -1.70 | 1.00 | 0.17 | görünür (%100) | hayır | 188 |
| A | `kutu3` | DedektorNokta | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.31 | 0.42 | 0.13 | görünür (%100) | evet | 76 |
| G | `muzikKutusu` | SurukleEsya | gizli çözüm | -0.60 | 1.75 | 0.42 | görünür (%100) | hayır | 78 |
| →2a | `sandikKilit` | Yuva | adımın yeri | -1.87 | 1.00 | 0.24 | görünür (%100) | hayır | 73 |
|  | `kutu1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.19 | 0.62 | 0.15 | görünür (%100) | hayır | 99 |
|  | `kutu4` | DedektorNokta | dikkat dağıtıcı / serbest | 0.60 | -0.88 | 0.13 | görünür (%100) | evet | 97 |

- **Çocuk başlangıcı:** x -1.15, z -1.90; bakış arka-sağ (23°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 49° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.4 m (kuş uçuşu 3.4 m)


---

## Seviye 93 — Büyükannenin fincan kulesi masanın kenarında sallanıyor: çocuk kuleyi çekip devirecek!

*EN:* Grandma's teacup tower is wobbling on the edge of the table: the kid will pull it down!

- **Dünya / World:** 3 · **Kimlik:** `D3_93_BorekVeranda` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil B (ada tezgâhlı (Yapi_MutfakAdasi bölümde boş yere)) · `Mutfak_B` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Tepsi dengede, verandadan kurabiye kokusu: çocuk burnunu havaya dikip bekliyor! / *The tray is balanced and there's a cookie smell from the porch: the kid is sniffing the air and waiting!*

![Seviye 93 kuşbakışı ve oyun kamerası](gorsel/Sv093.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tepsi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `tepsi` (dokun/al) «Sallanan fincan kulesine dokun, eğerek ya da kaydırarak yeşil ortada tut.» | dokun `tepsi`→`dengelendi` ⇒ durum `koku` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `tepsi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kule dengede ama çocuk hâlâ fincanlara uzanıyor!» | 2a: `kurabiyeTepsi` → `vantilatorOnu` «KAM 2 ile verandaya geç, kurabiye tepsisini vantilatörün önüne koy: koku mutfağa gelsin.» | dokun `koku`→`kokuCekti` ⇒ durum `bekle` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `masa` hedefine gider; varınca başarı — plan: «Mmm, kurabiye kokusu! Fincanları bırakıp kokunun peşinde.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `devrildi` | Kule devrildi: fincanlar şangır şungur, çay kedinin kucağına! | The tower toppled: cups crash everywhere, tea lands in the cat's lap! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2 | `tepsi` | Etkilesimli | çocuğun hedefi | 0.50 | 0.20 | 0.97 | görünür (%100) | evet | 199 |
| 2a | `kurabiyeTepsi` | SurukleEsya | oyuncu adımı | 5.50 | -0.30 | 0.01 | görünür (%100) (KAM 2) | evet (KAM 2) | 181 |
| 3 | `masa` | Etkilesimli | çocuğun hedefi | 0.50 | 0.20 | 0.36 | görünür (%67) | evet | 265 |
| G | `kurabiye` | SurukleEsya | gizli çözüm | -0.10 | 2.01 | 0.96 | dolap/çekmece içinde | hayır | 56 |
| →2a | `vantilatorOnu` | Yuva | adımın yeri | 6.50 | 1.17 | 0.01 | görünür (%100) (KAM 2) | evet (KAM 2) | 84 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | 1.50 | -1.20 | 0.16 | görünür (%100) | evet | 178 |
|  | `vantilator` | KokuBulutu | dikkat dağıtıcı / serbest | 6.41 | 0.89 | 0.17 | görünür (%100) (KAM 2) | evet (KAM 2) | 143 |

- **Çocuk başlangıcı:** x -0.75, z -1.95; bakış arka-sağ (30°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 63° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (VERANDA · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Kişiler / hayvanlar:** hayvan:Kedi (x 1.5, z -1.2)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.8 m (kuş uçuşu 1.8 m)


---

## Seviye 94 — Ters gün! Büyükanneye kum kalesi yapıyor: kalenin deniz kabuğu kumda kayıp, kovası kupkuru!

*EN:* Opposite day! Building a sandcastle for Grandma: the castle's seashell is lost in the sand and the bucket is bone dry!

- **Dünya / World:** 3 · **Kimlik:** `D3_94_KumKalesi` · **Tür:** Sirali · TersGun
- **Oda / Room:** PlajAvlu · şekil B (iskele tahtaları sağda düz (arkadan öne), arka sınır çit yerine alçak beyaz taş set) · `PlajAvlu_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kabuk kalenin tepesinde, kova su dolu: büyükanne kaleye bayıldı! / *The shell is on top of the castle and the bucket is full: Grandma loves the castle!*

![Seviye 94 kuşbakışı ve oyun kamerası](gorsel/Sv094.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tepe3` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `dedektor` (dokun/al) «Dedektörü kum tepeciklerinde gezdir, kayıp deniz kabuğunu bul.»<br>1b: `kabuk` → `kum` «Deniz kabuğunu kum kalesinin tepesine koy.» | koy `kabuk`→`kum` ⇒ durum `su` | dokun `minder`→`sisirildi` ⇒ BAŞARI [GİZLİ] |
| 2 | `kova` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kale süslendi! Şimdi kovaya su lazım.» | 2a: `hortum` (dokun/al) «Hortumu kovaya tut, kovayı suyla doldur. Kaleye tutma!» | dokun `kova`→`doldu` ⇒ durum `ver` | dokun `minder`→`sisirildi` ⇒ BAŞARI [GİZLİ] |
| 3 | `kova` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kova dolu! Çocuğa ver, kaleyi ıslatsın.» | 3a: `kova` → `cocuk` «Dolu kovayı çocuğa ver.» | koy `kova`→`cocuk` ⇒ BAŞARI | dokun `minder`→`sisirildi` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yikildi` | Kabuğu bulamadı, kaleyi yeniden kazdı: kale yıkıldı, ağlıyor! | Couldn't find the shell and dug the castle up again: it collapsed and the kid is crying! |  |
| `kuru` | Kuru kumla kule dikti: kale un ufak oldu! | Built a tower with dry sand: the castle crumbled to pieces! |  |
| `corba` | Hortumu kaleye tuttun: kum kalesi kum çorbasına döndü! | You sprayed the castle: the sandcastle turned into sand soup! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `tepe3` | DedektorNokta | çocuğun hedefi | 0.39 | 1.60 | 0.09 | görünür (%100) | evet | 138 |
| 1a | `dedektor` | SurukleEsya | oyuncu adımı | -1.63 | 0.57 | 0.11 | görünür (%100) | evet | 227 |
| 1b | `kabuk` | SurukleEsya | oyuncu adımı | 0.20 | -1.60 | 0.07 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 2,3,3a | `kova` | SurukleEsya | çocuğun hedefi | 0.75 | 0.20 | 0.14 | görünür (%100) | hayır | 89 |
| 2a | `hortum` | AkisKonisi | oyuncu adımı | -0.72 | 1.01 | 0.19 | görünür (%89) | evet | 691 |
| G | `minder` | SurukleEsya | gizli çözüm | -1.27 | -0.36 | 0.00 | görünür (%100) | evet | 350 |
| →1b | `kum` | Yuva | adımın yeri | -0.50 | 0.40 | 0.11 | görünür (%100) | evet | 165 |
|  | `pompa` | SurukleEsya | dikkat dağıtıcı / serbest | -0.91 | -0.94 | 0.17 | görünür (%100) | hayır | 169 |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.59 | -1.01 | 0.09 | görünür (%100) | evet | 224 |
|  | `tepe2` | DedektorNokta | dikkat dağıtıcı / serbest | 0.20 | -1.61 | 0.09 | görünür (%100) | hayır | 251 |

- **Çocuk başlangıcı:** x -2.05, z 0.95; bakış sağ (+x) (75°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 20° yatay / 33° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 10.5 m (kuş uçuşu 2.8 m)


---

## Seviye 95 — Delilleri karart! Her yer hamur kırıntısı, camda reçelli el izi, yüzü reçel: büyükanne 20 saniyede burada!

*EN:* Hide the evidence! Dough crumbs everywhere, a jammy handprint on the glass, a jammy face: Grandma is here in 20 seconds!

- **Dünya / World:** 3 · **Kimlik:** `D3_95_HamurPanik` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** 26 sn (süre bitene kadar kaza olmazsa başarı) · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Yerler süpürüldü, yüz silindi, cam parlıyor: büyükanne "Ne uslu torun!" dedi! / *Floor swept, face wiped, glass shining: Grandma said "What a good grandchild!"*

![Seviye 95 kuşbakışı ve oyun kamerası](gorsel/Sv095.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `supurge` (dokun/al) «Robot süpürgeye dokun, yerdeki hamur kırıntılarını süpür.»<br>1b: `pencereCami` (dokun/al) «Dolabın üstündeki camdaki reçelli el izini parmağınla sil.»<br>1c: `pecete` → `cocuk` «Masadaki peçeteyi çocuğa ver, reçelli yüzünü sil.» | koy `pecete`→`cocuk` ⇒ durum `silYuz`<br>dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |
| 2 | `-` hedefine gider; varınca bekler — plan: «Peçeteyi aldı: reçelli yüzünü sil!» | 2a: `yuz` (dokun/al) «Açılan pencerede çocuğun reçelli yüzünü parmağınla sil.» | dokun `yuz`→`silindi` ⇒ durum `son`<br>dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |
| 3 | `-` hedefine gider; varınca bekler — plan: «Yüz tertemiz! Kalan delilleri kaldır.» | 3a: `supurge` (dokun/al) «Robot süpürgeye dokun, yerdeki hamur kırıntılarını süpür.»<br>3b: `pencereCami` (dokun/al) «Dolabın üstündeki camdaki reçelli el izini parmağınla sil.» | dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 3

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `anneGordu` | Büyükanne kapıda: hamur her yerde, camda el izi… "Bu ne hâl?" | Grandma's at the door: dough everywhere, a handprint on the glass... "What is this mess?" |  |
| `carpti` | Bam! Süpürge çocuğa çarptı: un bulutu tavana! | Bam! The vacuum bumped into the kid: a flour cloud up to the ceiling! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a,3a,G | `supurge` | RobotSupurge | gizli çözüm | 1.60 | -1.60 | 0.06 | görünür (%100) | hayır | 164 |
| 1b,3b | `pencereCami` | Etkilesimli | oyuncu adımı | -0.10 | 2.22 | 1.40 | görünür (%100) | evet | 202 |
| 1c | `pecete` | SurukleEsya | oyuncu adımı | -0.40 | -0.35 | 0.80 | görünür (%100) | evet | 117 |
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
|  | `un` | SurukleEsya | dikkat dağıtıcı / serbest | -0.70 | -0.25 | 0.89 | görünür (%100) | evet | 163 |

- **Çocuk başlangıcı:** x -1.10, z 0.60; bakış arka-sol (300°); ilk hedefe açı -1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 32° yatay / 34° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.6, z -0.6)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 96 — Final! Çay saati: kurabiye kulesi sallanıyor, yün sepeti açık, çocuk gramofona tırmanacak!

*EN:* Finale! Tea time: the cookie tower is wobbling, the yarn basket is open, and the kid will climb up to the radio!

- **Dünya / World:** 3 · **Kimlik:** `D3_96_CaySaatiFinal` · **Tür:** Zincirleme
- **Oda / Room:** Salon · şekil B (L tipi (arka-sağ köşe 1,6 × 1,6 m içeri; pencere basamakta)) · `Salon_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kule dengede, kedi ışıkta, gramofonda ninni: büyükannenin çay saati kusursuz! / *The tower is balanced, the cat is in the light, a lullaby on the gramophone: Grandma's tea time is flawless!*

![Seviye 96 kuşbakışı ve oyun kamerası](gorsel/Sv096.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `fincanKulesi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `fincanKulesi` (dokun/al) «Kurabiye kulesine dokun, yeşil ortada dengede tut.» | dokun `fincanKulesi`→`dengelendi` ⇒ durum `yun` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `yumak` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kule dengede! Şimdi yün sepetine gidiyor.» | 2a: `ayna` (dokun/al) «Aynayı çevir: ışık halıya düşsün, kedi peşine takılsın.» | dokun `ayna`→`yansidi` ⇒ durum `radyo` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `radyo` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Kediyle ışık kovaladı, şimdi gramofona tırmanacak!» | 3a: `radyo` (dokun/al) «Gramofonda ninni plağını yakala: dalgaları üst üste oturt.» | dokun `radyo`→`frekansTuttu` ⇒ durum `son` | dokun `radyo`→`gizliFrekans` ⇒ BAŞARI [GİZLİ] |
| 4 | `kanepe` hedefine gider; varınca başarı — plan: «Ninni çalıyor… Kanepede esniyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 3

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `devrildi` | Kurabiye kulesi devrildi: fincanlar halıda, kurabiyeler kedide! | The cookie tower fell: cups on the rug, cookies on the cat! |  |
| `yun` | Yün sepetini boşalttı: salon rengârenk yumak denizi! | Emptied the yarn basket: the living room is a sea of colorful yarn! |  |
| `kamasti` | Işık gözüne geldi: çocuk sendeledi, çay tepsisi devrildi! | The light hit the kid's eyes: the kid stumbled and the tea tray tipped over! |  |
| `gramofon` | Gramofonun üstüne tırmandı: dolap sallandı, fincanlar tangır tungur! | He climbed on the gramophone: the cabinet wobbled, the cups clatter-clang! |  |
| `cizirti` | Rock plağı son ses: fincanlar tıngırdadı, biri yere! | Rock record at full volume: the cups rattled, and one fell to the floor! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `fincanKulesi` | Etkilesimli | çocuğun hedefi | -0.50 | -0.30 | 0.97 | görünür (%100) | evet | 240 |
| 2 | `yumak` | SurukleEsya | çocuğun hedefi | 1.92 | -0.63 | 0.10 | saklı (CamasirSepeti/Hasir içinde/altında; açılınca/kaldırılınca görünür) | evet | 84 |
| 2a | `ayna` | IsikYansima | oyuncu adımı | 0.15 | 1.05 | 0.18 | görünür (%78) | evet | 213 |
| 3,3a,G | `radyo` | Etkilesimli | gizli çözüm | 1.90 | 0.60 | 0.71 | görünür (%100) | evet | 139 |
| 4 | `kanepe` | Yuva | çocuğun hedefi | -0.60 | 1.75 | 0.35 | görünür (%100) | hayır | 212 |
| G | `top` | SurukleEsya | gizli çözüm | -1.60 | -1.20 | 0.06 | görünür (%100) | hayır | 65 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.40 | 0.81 | 0.16 | görünür (%100) | hayır | 192 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.90 | 0.55 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.90 | 0.55 | 0.19 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 2.10, z -0.10; bakış sol (−x) (266°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 53° yatay / 26° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.4, z 0.8)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.2 m (kuş uçuşu 5.2 m)


---

## Seviye 97 — Öğle uykusu yerine duvar saatini sökmek için dolaba tırmanacak!

*EN:* Instead of napping, the kid will climb the cupboard to take apart the wall clock!

- **Dünya / World:** 3 · **Kimlik:** `D3_97_TavsanGolge` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil A (dikdörtgen temel oda) · `CocukOdasi` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Duvarda dev tavşan gölgesi: çocuk tavşanla konuşa konuşa uyuyakaldı! / *A giant bunny shadow on the wall: the kid fell asleep chatting with the bunny!*

![Seviye 97 kuşbakışı ve oyun kamerası](gorsel/Sv097.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `saat` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `tavsan` → `lambaOnu` «Peluş tavşanı lambanın önüne koy: duvarda dev tavşan gölgesi açılsın!» | dokun `golgeLambasi`→`golgeAcik` ⇒ durum `uyku` | koy `dinozor`→`lambaOnu` ⇒ BAŞARI [GİZLİ] |
| 2 | `tavsan` hedefine gider; varınca başarı — plan: «Dev tavşan! Gölgeye bakarak ranzaya kıvrılıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `saat` | Dolaba tırmanıp saati söktü: zemberekler, dişliler her yerde! | Climbed the cupboard and took the clock apart: springs and gears everywhere! |  |
| `diken` | Kaktüsün gölgesi dev bir canavar oldu: çocuk korkup yastık savaşı başlattı! | The cactus shadow became a giant monster: the kid got scared and started a pillow fight! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `saat` | DuvarSaati | çocuğun hedefi | 1.40 | 1.96 | 1.47 | görünür (%100) | evet | 107 |
| 1a,2 | `tavsan` | SurukleEsya | çocuğun hedefi | 1.00 | -0.31 | 0.13 | görünür (%100) | evet | 98 |
| A | `golgeLambasi` | IsikYansima | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.55 | 0.69 | 0.20 | görünür (%100) | evet | 142 |
| G | `dinozor` | SurukleEsya | gizli çözüm | -1.45 | -0.05 | 0.66 | saklı (D3_Ranza/Iskelet içinde/altında; açılınca/kaldırılınca görünür) | hayır | 161 |
| →1a | `lambaOnu` | Yuva | adımın yeri | 0.55 | 0.98 | 0.01 | görünür (%100) | evet | 67 |
|  | `balina` | SurukleEsya | dikkat dağıtıcı / serbest | -1.39 | 0.61 | 0.60 | saklı (D3_Ranza/Iskelet içinde/altında; açılınca/kaldırılınca görünür) | hayır | 172 |
|  | `kaktus` | SurukleEsya | dikkat dağıtıcı / serbest | 1.50 | -1.20 | 0.16 | görünür (%100) | hayır | 119 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.40 | 1.70 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.40 | 1.70 | 0.19 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 1.45, z -0.50; bakış arka (+z) (359°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 53° yatay / 24° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.7 m (kuş uçuşu 2.7 m)


---

## Seviye 98 — Tek başına plaja kaçacak: kedi kapının anahtarını 4 saniye önce bir yere düşürdü!

*EN:* Running off to the beach alone: the cat dropped the door key somewhere 4 seconds ago!

- **Dünya / World:** 3 · **Kimlik:** `D3_98_PlajCantasi` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil A (dikdörtgen temel oda) · `Koridor` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kapı kilitli, çanta kapalı: çocuk halıda yüzme dersi veriyor! / *Door locked, bag closed: the kid is teaching swimming on the rug!*

![Seviye 98 kuşbakışı ve oyun kamerası](gorsel/Sv098.jpg)

*Not: bölüm açılışta kamera kaydı (geri sarma) oynatır; görsel, kayıt kapatılıp canlı ana dönülerek çekildi.*

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `plajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `cizme` (dokun/al) «Kayıtta kedi anahtarı sarı çizmeye düşürdü: çizmeye dokun.»<br>1b: `anahtar` → `kapiKilidi` «Anahtarı kapının kilidine tak.» | dokun `kapiKilidi`→`kapali` ⇒ durum `canta` | koy `denizYildizi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `plajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kapı kilitli! Plaj çantasından şnorkeli çıkaracak!» | 2a: `plajCantasi` (dokun/al) «Plaj çantasının fermuarını kapat.» | dokun `plajCantasi`→`fermuarKapali` ⇒ durum `son` | koy `denizYildizi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `ordek` hedefine gider; varınca başarı — plan: «Çanta kapandı! Ördeğiyle oyuna dönüyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kacti` | Plaj çantasını kaptı: kapı açıktı, pijamayla kumsala! | Grabbed the beach bag: the door was open, off to the beach in pajamas! |  |
| `firlatti` | Çantayı boşalttı: şnorkel, palet, havlu antreye yayıldı! | Emptied the bag: snorkel, flippers and towel all over the hallway! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2a | `plajCantasi` | Etkilesimli | çocuğun hedefi | -0.30 | 2.20 | 0.20 | görünür (%100) | evet | 107 |
| 1a | `cizme` | DokunEsya | oyuncu adımı | 0.86 | -1.47 | 0.14 | görünür (%100) | hayır | 143 |
| 1b | `anahtar` | SurukleEsya | oyuncu adımı | 0.85 | -1.51 | 0.00 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3 | `ordek` | SurukleEsya | çocuğun hedefi | -0.80 | 0.30 | 0.08 | görünür (%100) | evet | 76 |
| G | `denizYildizi` | SurukleEsya | gizli çözüm | 0.95 | 1.75 | 0.44 | görünür (%67) | evet | 57 |
| →1b | `kapiKilidi` | Yuva | adımın yeri | 0.40 | 2.74 | 0.90 | görünür (%56) | evet | 51 |
|  | `ayakkabiKutusu` | DokunEsya | dikkat dağıtıcı / serbest | -0.75 | -0.60 | 0.07 | görünür (%100) | evet | 222 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -0.40 | -1.89 | 0.17 | görünür (%100) | evet | 308 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `sirtCantasi` | DokunEsya | dikkat dağıtıcı / serbest | -0.75 | 1.11 | 0.28 | görünür (%100) | evet | 188 |

- **Çocuk başlangıcı:** x -0.85, z -1.30; bakış arka (+z) (9°); ilk hedefe açı 0°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 18° yatay / 42° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -0.4, z -1.9)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.2 m (kuş uçuşu 3.6 m)


---

## Seviye 99 — Kedi cam fanusun kenarında, çocuk koşuyor: fanus tehlikeli biçimde sallanıyor!

*EN:* The cat is on the edge of the glass fishbowl and the kid is running over: the bowl is wobbling dangerously!

- **Dünya / World:** 3 · **Kimlik:** `D3_99_SallananFanus` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kedi yumakta, fanus dengede: çocuk balıklara el sallıyor! / *The cat is on the yarn and the fishbowl is balanced: the kid is waving at the fish!*

![Seviye 99 kuşbakışı ve oyun kamerası](gorsel/Sv099.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `camFanus` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `yumak` → `kanepe` «Önce yumağı kanepeye at: kedi fanustan insin.» | koy `yumak`→`kanepe` ⇒ durum `denge` | koy `yem`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `camFanus` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn); hayvan `kedi` → `yumak` — plan: «Kedi yumağa koştu! Fanus hâlâ sallanıyor, çocuk da geliyor!» | 2a: `camFanus` (dokun/al) «Fanusa dokun, suyu dökmeden yeşil ortada dengede tut.» | dokun `camFanus`→`dengelendi` ⇒ durum `izle` | koy `yem`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `camFanus` hedefine gider; varınca başarı — plan: «Fanus sapasağlam! Balıkları izliyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sicradi` | Fanus sallandı: su halıya, balık yan kaba zıpladı! | The bowl wobbled: water on the rug, the fish jumped into the next bowl! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2a,3 | `camFanus` | Etkilesimli | çocuğun hedefi | 0.45 | 0.35 | 0.89 | görünür (%100) | evet | 118 |
| 1a,h2 | `yumak` | SurukleEsya | oyuncu adımı | -1.33 | -0.63 | 0.07 | görünür (%100) | evet | 139 |
| G | `yem` | SurukleEsya | gizli çözüm | 2.27 | -1.30 | 0.15 | dolap/çekmece içinde | hayır | 52 |
| →1a | `kanepe` | Yuva | adımın yeri | -0.60 | 1.75 | 0.35 | görünür (%100) | evet | 212 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 2.25 | -1.30 | 0.47 | ölçülmedi | - | - |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | 0.95 | 0.55 | 0.16 | çoğu örtülü (%11) | evet | 151 |

- **Çocuk başlangıcı:** x -2.05, z -1.00; bakış arka-sağ (62°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 32° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x 0.9, z 0.6)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.1 m (kuş uçuşu 2.1 m)


---

## Seviye 100 — 100. seviye! Çocuk bahçe hortumuyla misafir masasını sulayacak; büyükanne mutfakta telsiz başında!

*EN:* Level 100! The kid will hose down the guest table; Grandma is at the walkie-talkie in the kitchen!

- **Dünya / World:** 3 · **Kimlik:** `D3_100_TelsizYuz` · **Tür:** Zincirleme
- **Oda / Room:** Veranda · şekil A (dikdörtgen temel oda) · `Veranda` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~15 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Telsizden "Kurabiyeler çıktı!", çiçekler sulandı: 100. seviye kutlaması! / *"The cookies are ready!" on the walkie-talkie, and the flowers are watered: level 100 celebration!*

![Seviye 100 kuşbakışı ve oyun kamerası](gorsel/Sv100.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `masa` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `telsiz` (dokun/al) «KAM 2 ile mutfağa geç, telsizin frekansını büyükannenin kanalına oturt.» | dokun `telsiz`→`frekansTuttu` ⇒ durum `cicek` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `masa` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «"Kurabiyeler çıktı!" Ama çocuk hortumu masaya çevirdi bile!» | 2a: `hortum` (dokun/al) «Hortumu kapı önündeki çiçek saksılarına tut: masaya değil!» | dokun `cicek`→`sulandi` ⇒ durum `son` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `cicek1` hedefine gider; varınca başarı — plan: «Çiçekler ışıl ışıl! 100. seviye alkışı.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 3

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sel` | Misafir masası sırılsıklam: kurabiyeler hamur, peçeteler uçuyor! | The guest table is soaked: the cookies are mush and the napkins are flying! |  |
| `horoz` | Horoz kanalı: telsiz ÜÜRÜÜÜ! diye öttü, çocuk hortumu ters çevirdi! | The rooster channel: the walkie-talkie crowed COCK-A-DOODLE-DOO and the kid swung the hose around! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `masa` | Etkilesimli | çocuğun hedefi | 0.35 | 0.75 | 0.40 | görünür (%100) | evet | 234 |
| 1a | `telsiz` | SurukleEsya | oyuncu adımı | 6.29 | 1.25 | 0.62 | görünür (%100) (KAM 2) | evet (KAM 2) | 148 |
| 2a | `hortum` | AkisKonisi | oyuncu adımı | 1.07 | -0.20 | 0.19 | görünür (%100) | hayır | 690 |
| 3 | `cicek1` | SurukleEsya | çocuğun hedefi | -2.00 | 2.10 | 0.20 | görünür (%100) | hayır | 97 |
| G | `kurabiye` | SurukleEsya | gizli çözüm | 0.35 | 0.76 | 0.78 | görünür (%100) | evet | 60 |
|  | `cicek2` | SurukleEsya | dikkat dağıtıcı / serbest | -1.70 | 2.15 | 0.20 | görünür (%100) | hayır | 96 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 6.30 | 1.25 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 6.30 | 1.25 | 0.19 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -2.20, z -1.00; bakış arka-sağ (55°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 27° yatay / 43° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (MUTFAK · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.0 m (kuş uçuşu 4.0 m)


---

## Seviye 101 — Lavanta banyo tuzlarını dökmek için dolaba tırmanacak: dolabın anahtarı küvetin dibinde, tıpa buğulu aynanın arkasında!

*EN:* He'll climb the cabinet to pour the lavender bath salts: the cabinet key is at the bottom of the bathtub, the plug is behind the steamy mirror!

- **Dünya / World:** 3 · **Kimlik:** `D3_101_YuzenKilit` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~15 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ayna parladı, anahtar yüzdü, dolap kilitlendi: çocuk ördeklerini küvette yüzdürüyor! / *The mirror shines, the key floats, the cabinet locks: the kid is sailing their ducks in the bathtub!*

![Seviye 101 kuşbakışı ve oyun kamerası](gorsel/Sv101.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kilit` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `buharliAyna` (dokun/al) «Lavabonun üstündeki buğulu aynayı parmağınla sil: arkasındaki raftan tıpa düşecek.» | dokun `buharliAyna`→`buharSilindi` ⇒ durum `kova` | koy `ordek`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kilit` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Tıpa düştü! Ama çocuk hâlâ dolaba tırmanacak.» | 2a: `tipa` → `gider` «Tıpayı küvetin dibindeki gidere tak.»<br>2b: `musluk` (dokun/al) «Musluğu aç: anahtar suyla yüzeye çıksın.» | dokun `kuvet`→`yuzdu` ⇒ durum `kilit` | koy `ordek`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kilit` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Anahtar yüzdü! Çocuk dolabın kapağına uzanıyor!» | 3a: `anahtar` → `kilit` «Yüzen anahtarı al, banyo dolabının kilidine tak.» | koy `anahtar`→`kilit` ⇒ durum `oyna` | koy `ordek`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `kuvet` hedefine gider; varınca başarı — plan: «Dolap kilitli! Küvetteki suya dönüyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `tuz` | Dolaba tırmandı: lavanta tuzları küvete, banyo mor köpük denizi! | He climbed the cabinet: lavender salts into the bathtub, a purple foam sea in the bathroom! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3,→3a | `kilit` | Yuva | çocuğun hedefi | 0.00 | 1.00 | 0.59 | dolap/çekmece içinde | evet | 92 |
| 1a | `buharliAyna` | Etkilesimli | oyuncu adımı | -1.00 | 1.47 | 1.32 | görünür (%100) | hayır | 327 |
| 2a | `tipa` | SurukleEsya | oyuncu adımı | -0.99 | 1.30 | 0.96 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 2b | `musluk` | DokunEsya | oyuncu adımı | 1.01 | 1.43 | 0.72 | görünür (%100) | evet | 122 |
| 3a | `anahtar` | SurukleEsya | oyuncu adımı | 1.09 | 0.44 | 0.11 | saklı (kuvet/Kuvet içinde/altında; açılınca/kaldırılınca görünür) | evet | 67 |
| 4 | `kuvet` | SuKaldirma | çocuğun hedefi | 1.10 | 0.68 | 0.33 | görünür (%100) | evet | 598 |
| G | `ordek` | SurukleEsya | gizli çözüm | -1.00 | 1.22 | 0.14 | dolap/çekmece içinde | hayır | 91 |
| →2a | `gider` | Yuva | adımın yeri | 1.10 | 1.23 | 0.11 | görünür (%100) | evet | 71 |
|  | `cekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.00 | 1.17 | 0.62 | ölçülmedi | - | - |
|  | `cekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.00 | 1.17 | 0.41 | ölçülmedi | - | - |
|  | `cekmece3` | Acilir | dikkat dağıtıcı / serbest | 0.00 | 1.17 | 0.21 | ölçülmedi | - | - |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -1.00 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -1.17 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | -0.10 | 0.10 | 0.01 | görünür (%100) | evet | 367 |

- **Çocuk başlangıcı:** x -0.60, z -1.00; bakış arka (+z) (17°); ilk hedefe açı 0°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 38° yatay / 49° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.0 m (kuş uçuşu 2.0 m)


---

## Seviye 102 — Elektrikli pompayla dev şişme havuzu patlayana kadar şişirecek!

*EN:* The kid will inflate the giant pool with the electric pump until it bursts!

- **Dünya / World:** 3 · **Kimlik:** `D3_102_SismeKablo` · **Tür:** Sirali
- **Oda / Room:** PlajAvlu · şekil A (dikdörtgen temel oda) · `PlajAvlu` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Pompa sustu, simit şişti: çocuk simidiyle kumda yüzme taklidi yapıyor! / *The pump is quiet and the swim ring is inflated: the kid is pretending to swim in the sand!*

![Seviye 102 kuşbakışı ve oyun kamerası](gorsel/Sv102.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sismeHavuz` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `priz` (dokun/al) «Üçlü prizde elektrikli pompanın (çark simgeli) fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `simit` | dokun `salter`→`kapali` ⇒ BAŞARI [BEDEL]<br>koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `sismeHavuz` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Elektrikli pompa sustu! Şimdi ağzıyla şişirmeye uğraşıyor.» | 2a: `pompa` (dokun/al) «El pompasına dokun, küçük simidi yeşil bölgeye kadar şişir: fazlası patlar!» | dokun `minder`→`sisirildi` ⇒ durum `ver` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `minder` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Simit hazır! Çocuğa ver.» | 3a: `minder` → `cocuk` «Şişmiş simidi çocuğa ver.» | koy `minder`→`cocuk` ⇒ BAŞARI | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `patladi` | PAAAT! Dev havuz patladı: şemsiye havalandı, kum yağmuru! | POP! The giant pool burst: the umbrella flew off, it's raining sand! |  |
| `simit` | Fazla şişirdin: simit PAT diye patladı, çocuk kumun içine oturdu! | Too much air: the swim ring went POP and the kid sat down in the sand! |  |
| `dus` | Yanlış fiş: dış duş fışkırdı, çocuk sırılsıklam! | Wrong plug: the outdoor shower burst on, the kid is soaked! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `sismeHavuz` | Etkilesimli | çocuğun hedefi | -1.40 | 0.30 | 0.04 | görünür (%100) | evet | 340 |
| 1a | `priz` | Etkilesimli | oyuncu adımı | 0.90 | 2.21 | 0.05 | görünür (%100) | evet | 68 |
| 2a | `pompa` | SurukleEsya | oyuncu adımı | 1.19 | 0.81 | 0.17 | görünür (%100) | evet | 98 |
| 3,3a | `minder` | SurukleEsya | çocuğun hedefi | 1.76 | 0.30 | 0.00 | görünür (%100) | hayır | 211 |
| B | `salter` | DokunEsya | bedelli çözüm | 1.70 | 2.43 | 1.38 | dolap/çekmece içinde | evet | 33 |
| G | `gozluk` | SurukleEsya | gizli çözüm | -1.50 | -1.20 | 0.05 | görünür (%100) | evet | 141 |
|  | `sigortaKutusu` | Acilir | dikkat dağıtıcı / serbest | 1.70 | 2.43 | 1.45 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 2.15, z 2.00; bakış ön-sol (244°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 34° yatay / 30° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.7 m (kuş uçuşu 4.7 m)


---

## Seviye 103 — Pencereden büyükannenin serasına oyuncak uçak fırlatacak: pencere anahtarı kutulardan birinde, şeffaf kumbaranın içinde!

*EN:* The kid will throw a toy plane out the window into Grandma's greenhouse: the window key is in one of the boxes, inside a clear piggy bank!

- **Dünya / World:** 3 · **Kimlik:** `D3_103_YastikDedektor` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil B (L tipi (arka-sağ köşe 1,2 × 1,2 m içeri)) · `CocukOdasi_B` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Pencere kilitli: uçak halıdaki pistine indi, çocuk kule görevlisi! / *Window locked: the plane landed on its rug runway, the kid is air traffic control!*

![Seviye 103 kuşbakışı ve oyun kamerası](gorsel/Sv103.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `pencereKilidi` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `dedektor` (dokun/al) «Dedektörü dört kutunun üstünde gezdir; en hızlı bip sesi gelen kutuya dokun!» | dokun `kutu2`→`bulundu` ⇒ durum `labirent` | koy `gemi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `pencereKilidi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kutudan şeffaf kumbara çıktı! Çocuk pencereye yürüyor.» | 2a: `kumbara` (dokun/al) «Kumbaraya dokun, eğerek ya da kaydırarak anahtarı labirentten çıkar.» | dokun `kumbara`→`labirentBitti` ⇒ durum `kilit` | koy `gemi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `pencereKilidi` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Anahtar çıktı! Ama uçak çoktan kanatlanmak üzere!» | 3a: `anahtar` → `pencereKilidi` «Anahtarı pencere kolunun kilidine tak.» | koy `anahtar`→`pencereKilidi` ⇒ durum `pist` | koy `gemi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `kutu4` hedefine gider; varınca başarı — plan: «Pencere kilitli! Uçağı halıya indiriyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `ucak` | Uçağı pencereden fırlattı: büyükannenin serasında cam şıngırtısı! | Threw the plane out the window: glass tinkling in Grandma's greenhouse! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3,→3a | `pencereKilidi` | Yuva | çocuğun hedefi | -0.40 | 1.94 | 1.08 | görünür (%56) | evet | 70 |
| 1a | `dedektor` | SurukleEsya | oyuncu adımı | -1.33 | -1.33 | 0.11 | görünür (%100) | evet | 354 |
| 2a | `kumbara` | Etkilesimli | oyuncu adımı | 0.20 | 1.19 | 0.12 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3a | `anahtar` | SurukleEsya | oyuncu adımı | 0.19 | 1.19 | 0.07 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 4 | `kutu4` | DedektorNokta | çocuğun hedefi | 0.50 | -0.98 | 0.13 | görünür (%100) | hayır | 115 |
| A | `kutu2` | DedektorNokta | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.19 | 1.22 | 0.13 | görünür (%100) | evet | 90 |
| G | `gemi` | SurukleEsya | gizli çözüm | 0.90 | 0.39 | 0.63 | görünür (%100) | hayır | 143 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.90 | 0.34 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.90 | 0.34 | 0.19 | ölçülmedi | - | - |
|  | `kutu1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.19 | -0.38 | 0.15 | görünür (%100) | evet | 140 |
|  | `kutu3` | DedektorNokta | dikkat dağıtıcı / serbest | 1.31 | 0.22 | 0.13 | görünür (%78) | hayır | 89 |

- **Çocuk başlangıcı:** x -1.43, z -0.69; bakış arka (+z) (20°); ilk hedefe açı 1°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 26° yatay / 47° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.2 m (kuş uçuşu 4.0 m)


---

## Seviye 104 — Final! Büyük avlu şovu: süs küpüne taş atacak, sandığı kırmaya uğraşacak, sonra güneş kremiyle duvara resim yapacak!

*EN:* Finale! The big yard show: the kid will throw a stone at the decorative jar, try to break the chest, then paint the wall with sunscreen!

- **Dünya / World:** 3 · **Kimlik:** `D3_104_AvluFinal` · **Tür:** Zincirleme
- **Oda / Room:** PlajAvlu · şekil B (iskele tahtaları sağda düz (arkadan öne), arka sınır çit yerine alçak beyaz taş set) · `PlajAvlu_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 50 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~18 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Işık kumda, sandık açık, düdük çocuğun elinde: avlu şovu alkışlarla bitti! / *Light on the sand, chest open, whistle in hand: the yard show ended with applause!*

![Seviye 104 kuşbakışı ve oyun kamerası](gorsel/Sv104.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sus` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `ayna` (dokun/al) «Aynayı çevir: ışık kum köşesine düşsün, çocuk peşinden gitsin. Fazla çevirme!» | dokun `ayna`→`yansidi` ⇒ durum `kova` | koy `gunesSapkasi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `oyuncakKutusu` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Işığı kovaladı! Şimdi kilitli oyuncak sandığını kırmaya uğraşacak.» | 2a: `tipa` → `gider` «Tıpayı derin kovanın dibindeki gidere tak.»<br>2b: `hortum` (dokun/al) «Hortumu kovaya tut: anahtar suyla yüzsün.» | dokun `suKovasi`→`yuzdu` ⇒ durum `sandik` | koy `gunesSapkasi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `oyuncakKutusu` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Anahtar yüzdü! Sandığı tekmelemeye başladı bile.» | 3a: `anahtar` → `sandikKilit` «Anahtarla oyuncak sandığının kilidini aç.» | dokun `oyuncakKutusu`→`acik` ⇒ durum `duduk` | koy `gunesSapkasi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `sus` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Sandık açık! Son plan: güneş kremiyle duvara resim!» | 4a: `dedektor` (dokun/al) «Dedektörü kum tepeciklerinde gezdir, düdüklü deniz kabuğunu bul.»<br>4b: `kabuk` → `cocuk` «Düdüklü kabuğu çocuğa ver.» | koy `kabuk`→`cocuk` ⇒ BAŞARI | koy `gunesSapkasi`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kup` | Süs küpüne taş attı: küp çatladı, içinden kum aktı! | Threw a stone at the jar: it cracked and sand poured out! |  |
| `kamasti` | Işık gözüne geldi: çocuk kum havuzuna yuvarlandı! | The light hit the kid's eyes: the kid rolled into the sandpit! |  |
| `sandik` | Sandığı tekmeledi: kapak fırladı, kum oyuncakları avluya saçıldı! | Kicked the chest: the lid flew open and sand toys scattered across the yard! |  |
| `krem` | Güneş kremini duvara sıktı: beyaz duvarda dev kremli güneş! | Squirted sunscreen on the wall: a giant creamy sun on the white wall! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,4 | `sus` | SurukleEsya | çocuğun hedefi | -1.00 | 1.00 | 0.16 | görünür (%100) | evet | 114 |
| 1a | `ayna` | IsikYansima | oyuncu adımı | -0.70 | 0.10 | 0.18 | görünür (%100) | evet | 273 |
| 2,3 | `oyuncakKutusu` | DokunEsya | çocuğun hedefi | 1.00 | -1.00 | 0.17 | görünür (%100) | hayır | 181 |
| 2a | `tipa` | SurukleEsya | oyuncu adımı | -0.99 | -0.40 | 0.06 | görünür (%100) | evet | 84 |
| 2b | `hortum` | AkisKonisi | oyuncu adımı | -0.72 | 1.01 | 0.19 | görünür (%100) | evet | 691 |
| 3a | `anahtar` | SurukleEsya | oyuncu adımı | 0.74 | 0.19 | 0.04 | saklı (suKovasi/Govde içinde/altında; açılınca/kaldırılınca görünür) | evet | 54 |
| 4a | `dedektor` | SurukleEsya | oyuncu adımı | -1.63 | 0.57 | 0.11 | görünür (%100) | hayır | 227 |
| 4b | `kabuk` | SurukleEsya | oyuncu adımı | 0.10 | -1.70 | 0.07 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| A | `suKovasi` | SuKaldirma | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.75 | 0.20 | 0.29 | görünür (%100) | evet | 187 |
| G | `gunesSapkasi` | SurukleEsya | gizli çözüm | -2.00 | 0.20 | 0.07 | görünür (%100) | hayır | 200 |
| →2a | `gider` | Yuva | adımın yeri | 0.75 | 0.20 | 0.04 | görünür (%100) | evet | 64 |
| →3a | `sandikKilit` | Yuva | adımın yeri | 1.17 | -1.00 | 0.24 | görünür (%100) | hayır | 68 |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.59 | -1.21 | 0.09 | görünür (%100) | hayır | 231 |
|  | `tepe2` | DedektorNokta | dikkat dağıtıcı / serbest | 0.10 | -1.71 | 0.09 | görünür (%100) | hayır | 258 |
|  | `tepe3` | DedektorNokta | dikkat dağıtıcı / serbest | 0.39 | 1.60 | 0.09 | görünür (%100) | evet | 138 |

- **Çocuk başlangıcı:** x 2.15, z 1.85; bakış sol (−x) (255°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 35° yatay / 28° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 6.5 m (kuş uçuşu 5.8 m)


---

## Seviye 105 — Üst üste dizili reçel kavanozlarının en alttakini çekmeye gidiyor!

*EN:* The kid is going to pull the bottom jar out of the stacked jam jars!

- **Dünya / World:** 3 · **Kimlik:** `D3_105_RecelDenge` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil B (ada tezgâhlı (Yapi_MutfakAdasi bölümde boş yere)) · `Mutfak_B` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kavanozlar dengede, mutfakta elmalı turta kokusu: çocuk burnunu havaya dikti! / *The jars are balanced and the kitchen smells of apple pie: the kid is sniffing the air!*

![Seviye 105 kuşbakışı ve oyun kamerası](gorsel/Sv105.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kavanoz` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `kavanoz` (dokun/al) «Sallanan reçel kavanozlarına dokun, yeşil ortada dengede tut!» | dokun `kavanoz`→`dengelendi` ⇒ durum `koku` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kavanoz` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kavanozlar dengede ama çocuk hâlâ en alttakine uzanıyor!» | 2a: `turta` → `vantilatorOnu` «Dolabın üstündeki sıcak elmalı turtayı vantilatörün önüne koy: koku yayılsın.» | dokun `koku`→`kokuCekti` ⇒ durum `bekle` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `vantilator` hedefine gider; varınca başarı — plan: «Elmalı turta kokusu! Kavanozları bırakıp kokunun peşinde.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `devrildi` | Kavanoz kulesi devrildi: mutfakta gökkuşağı renginde reçel gölü! | The jar tower fell: a rainbow-colored jam lake in the kitchen! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2 | `kavanoz` | Etkilesimli | çocuğun hedefi | 0.40 | 0.10 | 0.97 | görünür (%100) | evet | 207 |
| 2a | `turta` | SurukleEsya | oyuncu adımı | -0.10 | 2.00 | 0.97 | dolap/çekmece içinde | hayır | 103 |
| 3 | `vantilator` | KokuBulutu | çocuğun hedefi | 1.49 | -1.21 | 0.17 | görünür (%100) | evet | 118 |
| G | `elma` | SurukleEsya | gizli çözüm | -1.40 | -1.30 | 0.06 | görünür (%100) | evet | 57 |
| →2a | `vantilatorOnu` | Yuva | adımın yeri | 1.72 | -1.02 | 0.01 | görünür (%100) | evet | 70 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -0.75, z -1.95; bakış arka-sağ (30°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 63° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.3 m (kuş uçuşu 2.3 m)


---

## Seviye 106 — Bonus! Guguklu saate tırmanmaya hazırlanıyor: gölge, radyo ya da fırıldak; üç yoldan biri yeter!

*EN:* Bonus! Getting ready to climb the cuckoo clock: a shadow, the radio or the pinwheel; any one of three ways will do!

- **Dünya / World:** 3 · **Kimlik:** `D3_106_YazlikBonus` · **Tür:** Sirali · Bonus
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~5 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çocuk oyalandı, guguklu saat sapasağlam: bonus tamam! / *The kid is distracted and the cuckoo clock is safe: bonus complete!*

![Seviye 106 kuşbakışı ve oyun kamerası](gorsel/Sv106.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `saat` hedefine gider; varınca kaza (ağır çekim sayacı) (26 sn) | 1a: `tavsan` → `lambaOnu` «Peluş tavşanı gölge lambasının önüne koy: duvarda dev tavşan! (Radyo ya da fırıldak da olur.)» | dokun `golgeLambasi`→`golgeAcik` ⇒ BAŞARI<br>dokun `radyo`→`frekansTuttu` ⇒ BAŞARI<br>dokun `firilak`→`dondu` ⇒ BAŞARI | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `guguk` | Saate tırmandı: guguk kuşu fırladı, çocuğun kafasına kondu! | Climbed up to the clock: the cuckoo popped out and landed on the kid's head! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `saat` | DuvarSaati | çocuğun hedefi | 0.60 | 2.44 | 1.57 | görünür (%78) | evet | 96 |
| 1a | `tavsan` | SurukleEsya | oyuncu adımı | -0.50 | -0.89 | 0.13 | görünür (%100) | hayır | 117 |
| A | `firilak` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.30 | -0.90 | 0.14 | görünür (%100) | hayır | 94 |
| A | `golgeLambasi` | IsikYansima | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -1.31 | 0.51 | 0.20 | görünür (%100) | evet | 154 |
| A | `radyo` | Etkilesimli | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.89 | 1.00 | 0.65 | görünür (%100) | hayır | 97 |
| →1a | `lambaOnu` | Yuva | adımın yeri | -1.56 | 0.65 | 0.01 | görünür (%100) | evet | 75 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.90 | 0.95 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.90 | 0.95 | 0.19 | ölçülmedi | - | - |
|  | `sacKurutma` | SurukleEsya | dikkat dağıtıcı / serbest | 0.42 | -1.59 | 0.14 | görünür (%100) | hayır | 149 |

- **Çocuk başlangıcı:** x -2.20, z -1.00; bakış arka-sağ (39°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 22° yatay / 33° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.3 m (kuş uçuşu 4.1 m)


---

## Seviye 107 — Veranda fıskiyesi açık, çocuk kuruyan çarşaflara koşuyor: vana dolabının anahtarı şeffaf kutuda!

*EN:* The porch sprinkler is on and the kid is running to the drying sheets: the valve cabinet key is in the clear box!

- **Dünya / World:** 3 · **Kimlik:** `D3_107_PlajKutuVana` · **Tür:** Sirali
- **Oda / Room:** Veranda · şekil A (dikdörtgen temel oda) · `Veranda` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Vana kapandı, çarşaflar kupkuru: çocuk verandada güneşleniyor! / *Valve closed, sheets bone dry: the kid is sunbathing on the porch!*

![Seviye 107 kuşbakışı ve oyun kamerası](gorsel/Sv107.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `carsaf` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `kumbara` (dokun/al) «Masadaki şeffaf kutuya dokun, eğerek anahtarı labirentten çıkar.» | dokun `kumbara`→`labirentBitti` ⇒ durum `kilit` | koy `carsaf`→`sepet` ⇒ BAŞARI [GİZLİ] |
| 2 | `carsaf` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Anahtar çıktı! Çocuk çarşaflara bir adım daha yaklaştı.» | 2a: `anahtar` → `kilit` «Anahtarı kapının yanındaki vana dolabının kilidine tak.» | koy `anahtar`→`kilit` ⇒ durum `vana` | koy `carsaf`→`sepet` ⇒ BAŞARI [GİZLİ] |
| 3 | `carsaf` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Dolap açıldı! Fıskiye hâlâ fışkırıyor, vanayı kapat!» | 3a: `vana` (dokun/al) «Kapının yanındaki vanaya dokun: suyu kapat.» | dokun `vana`→`kapali` ⇒ durum `son` | koy `carsaf`→`sepet` ⇒ BAŞARI [GİZLİ] |
| 4 | `saksi` hedefine gider; varınca başarı — plan: «Su kesildi! Çiçeklere bakıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `islak` | Çarşafları fıskiyeye tuttu: veranda çamaşırhaneye döndü! | Held the sheets under the sprinkler: the porch turned into a laundry! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3,G | `carsaf` | SurukleEsya | gizli çözüm | 0.97 | -0.39 | 0.48 | görünür (%100) | evet | 287 |
| 1a | `kumbara` | Etkilesimli | oyuncu adımı | 0.35 | 0.74 | 0.88 | görünür (%100) | evet | 84 |
| 2a | `anahtar` | SurukleEsya | oyuncu adımı | 0.34 | 0.74 | 0.81 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3a | `vana` | DokunEsya | oyuncu adımı | -0.71 | 2.43 | 0.70 | görünür (%100) | hayır | 79 |
| 4 | `saksi` | SurukleEsya | çocuğun hedefi | -2.00 | 2.10 | 0.20 | görünür (%100) | hayır | 97 |
| A | `sepet` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -1.90 | 0.30 | 0.51 | görünür (%100) | hayır | 90 |
| →2a | `kilit` | Yuva | adımın yeri | 0.15 | 2.00 | 0.63 | dolap/çekmece içinde | evet | 56 |
|  | `cekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.15 | 2.17 | 0.66 | ölçülmedi | - | - |
|  | `cekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.15 | 2.17 | 0.46 | ölçülmedi | - | - |
|  | `cekmece3` | Acilir | dikkat dağıtıcı / serbest | 0.15 | 2.17 | 0.25 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 0.05, z 1.65; bakış ön-sağ (155°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 45° yatay / 25° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.4 m (kuş uçuşu 4.4 m)


---

## Seviye 108 — Antre kapısı açık, çocuk plaj çantasıyla kumsala kaçacak: kedi kapının anahtarını veranda saksılarına gömmüş!

*EN:* The hallway door is open and the kid will run to the beach with the beach bag: the cat buried the door key in the porch flower pots!

- **Dünya / World:** 3 · **Kimlik:** `D3_108_KumsalKacagi` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil A (dikdörtgen temel oda) · `Koridor` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kapı kilitli, çanta kapalı: çocuk antrede kumdan kale çiziyor! / *Door locked, bag closed: the kid is drawing a sandcastle in the hallway!*

![Seviye 108 kuşbakışı ve oyun kamerası](gorsel/Sv108.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `plajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `dedektor` (dokun/al) «KAM 2 ile verandaya geç, dedektörü saksı toprağında gezdir; en hızlı bip eden yere dokun.» | dokun `tepe3`→`bulundu` ⇒ durum `kilit` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `plajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Anahtar bulundu! Çocuk çantayı sırtlandı bile.» | 2a: `anahtar` → `kapiKilidi` «Anahtarı antre kapısının kilidine tak.» | koy `anahtar`→`kapiKilidi` ⇒ durum `canta` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `plajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Kapı kilitli! Plaj çantasını boşaltacak!» | 3a: `plajCantasi` (dokun/al) «Plaj çantasının fermuarını kapat.» | dokun `plajCantasi`→`fermuarKapali` ⇒ durum `son` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `kedi` hedefine gider; varınca başarı — plan: «Çanta kapandı! Kediyi sevmeye gidiyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kacti` | Kapı açıktı: çanta sırtında kumsala, yosunlu kayalara! | The door was open: off to the beach and the mossy rocks with the bag on the back! |  |
| `bosalti` | Çantayı boşalttı: kum, yosun ve bir yengeç antrede geziniyor! | Emptied the bag: sand, seaweed and a crab wandering around the hallway! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3,3a | `plajCantasi` | Etkilesimli | çocuğun hedefi | -0.30 | 2.20 | 0.20 | görünür (%100) | evet | 107 |
| 1a | `dedektor` | SurukleEsya | oyuncu adımı | 5.87 | -1.13 | 0.11 | görünür (%100) (KAM 2) | hayır (KAM 2) | 334 |
| 2a | `anahtar` | SurukleEsya | oyuncu adımı | 5.39 | 0.69 | 0.07 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 4 | `kedi` | Hayvan | çocuğun hedefi | -0.60 | -1.60 | 0.16 | görünür (%100) | evet | 301 |
| A | `tepe3` | DedektorNokta | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 5.39 | 0.70 | 0.09 | görünür (%100) (KAM 2) | evet (KAM 2) | 275 |
| G | `gozluk` | SurukleEsya | gizli çözüm | 0.90 | 1.75 | 0.85 | görünür (%100) | evet | 80 |
| →2a | `kapiKilidi` | Yuva | adımın yeri | 0.40 | 2.74 | 0.90 | görünür (%56) | evet | 51 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | 5.50 | -0.71 | 0.09 | görünür (%100) (KAM 2) | evet (KAM 2) | 251 |
|  | `tepe2` | DedektorNokta | dikkat dağıtıcı / serbest | 6.39 | 0.89 | 0.09 | görünür (%100) (KAM 2) | evet (KAM 2) | 239 |
|  | `tepe4` | DedektorNokta | dikkat dağıtıcı / serbest | 6.50 | -0.11 | 0.09 | görünür (%100) (KAM 2) | evet (KAM 2) | 273 |

- **Çocuk başlangıcı:** x 0.00, z -1.60; bakış arka (+z) (355°); ilk hedefe açı 0°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 23° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (VERANDA · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Kişiler / hayvanlar:** hayvan:Kedi (x -0.6, z -1.6)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.5 m (kuş uçuşu 5.5 m)


---

## Seviye 109 — Kuş yemliğini devirip süs havuzuna kum dökecek!

*EN:* The kid will knock over the bird feeder and pour sand into the little pond!

- **Dünya / World:** 3 · **Kimlik:** `D3_109_KusBanyosu` · **Tür:** Sirali
- **Oda / Room:** PlajAvlu · şekil A (dikdörtgen temel oda) · `PlajAvlu` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~6 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kuş banyosu dolu, çitte gökkuşağı: çocuk kuşlarla birlikte ışığı izliyor! / *The bird bath is full and there's a rainbow on the fence: the kid is watching the light with the birds!*

![Seviye 109 kuşbakışı ve oyun kamerası](gorsel/Sv109.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kusYemligi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `hortum` (dokun/al) «Hortumu kuş banyosuna tut, suyla doldur. Yemliğe tutma!» | dokun `kusBanyosu`→`doldu` ⇒ durum `ayna` | koy `yem`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `ayna`→`yansidi` ⇒ durum `doldur2` |
| 2 | `kusYemligi` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kuş banyosu doldu! Ama çocuk hâlâ yemliğe gidiyor.» | 2a: `ayna` (dokun/al) «Aynayı çevir: ışık suya düşsün, çitte gökkuşağı belirsin!» | dokun `ayna`→`yansidi` ⇒ BAŞARI | koy `yem`→`cocuk` ⇒ BAŞARI [GİZLİ] |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `doldur2` | `kusYemligi` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Işık hazır ama kuş banyosu boş: gökkuşağı için su lazım!» | a: `hortum` (dokun/al) «Hortumu kuş banyosuna tut, suyla doldur.» | dokun `kusBanyosu`→`doldu` ⇒ BAŞARI<br>koy `yem`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `devirdi` | Yemliği devirdi: kuş yemi kumda, süs havuzu kum çorbası! | Knocked over the feeder: bird seed in the sand, the pond is sand soup! |  |
| `yemlik` | Hortumu yemliğe tuttun: yemler hamur oldu, kuşlar küstü! | You sprayed the feeder: the seed turned to mush and the birds are upset! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `kusYemligi` | Etkilesimli | çocuğun hedefi | 1.40 | 1.00 | 0.17 | görünür (%100) | evet | 91 |
| 1a | `hortum` | AkisKonisi | oyuncu adımı | -0.81 | 0.20 | 0.19 | görünür (%100) | evet | 648 |
| 2a | `ayna` | IsikYansima | oyuncu adımı | -1.50 | -1.20 | 0.18 | görünür (%100) | evet | 376 |
| A | `kusBanyosu` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.60 | 1.50 | 0.14 | görünür (%100) | evet | 77 |
| G | `yem` | SurukleEsya | gizli çözüm | 1.95 | 1.55 | 0.09 | görünür (%100) | evet | 44 |
|  | `denizKabugu` | SurukleEsya | dikkat dağıtıcı / serbest | -1.90 | -0.30 | 0.02 | görünür (%100) | hayır | 76 |
|  | `kurek` | SurukleEsya | dikkat dağıtıcı / serbest | 1.89 | 0.33 | 0.01 | görünür (%100) | evet | 101 |

- **Çocuk başlangıcı:** x -1.68, z -1.23; bakış arka-sağ (54°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 40° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.3 m (kuş uçuşu 3.0 m)


---

## Seviye 110 — Ters gün! Büyükanneye doğum günü sürprizi: krema taşmak üzere, pasta sallanıyor, radyoda şarkı yok!

*EN:* Opposite day! A birthday surprise for Grandma: the cream is about to overflow, the cake is wobbling and there's no song on the radio!

- **Dünya / World:** 3 · **Kimlik:** `D3_110_BuyukannePasta` · **Tür:** Sirali · TersGun
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Krema dolu, pasta dengede, radyoda "İyi ki doğdun": büyükanne gözyaşları içinde! / *Cream filled, cake balanced, "Happy Birthday" on the radio: Grandma is in tears!*

![Seviye 110 kuşbakışı ve oyun kamerası](gorsel/Sv110.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sebil` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `bardak` → `muslukYuvasi` «Krema kabını krema makinesinin musluğunun altına koy.»<br>1b: `sebil` (dokun/al) «Makineye dokun, kremayı taşırmadan çizgiye kadar doldur.» | dokun `bardak`→`doldu` ⇒ durum `pasta` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `pasta` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Krema hazır! Pastayı süslemeye koşuyor ama katlar sallanıyor!» | 2a: `pasta` (dokun/al) «Pastaya dokun, üç katı yeşil ortada dengede tut.» | dokun `pasta`→`dengelendi` ⇒ durum `muzik` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `radyo` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Pasta dimdik! Şimdi doğum günü şarkısı lazım.» | 3a: `radyo` (dokun/al) «Radyoda doğum günü şarkısını yakala: dalgaları üst üste oturt.» | dokun `radyo`→`frekansTuttu` ⇒ BAŞARI | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 3

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `krema` | Kremayı kendisi sıktı: tavana kadar dondurma gibi krema! | Squeezed the cream himself: cream up to the ceiling like ice cream! |  |
| `tasti` | Krema taştı: tezgâh, yer, kedi… her yer krema! | The cream overflowed: counter, floor, cat... cream everywhere! |  |
| `devrildi` | Pasta devrildi: üç kat çilekli pasta yerde! | The cake fell: three layers of strawberry cake on the floor! |  |
| `sessiz` | Şarkıyı yetiştiremedi: büyükanne kapıda, sürpriz kaçtı! | The song wasn't ready in time: Grandma's at the door, surprise spoiled! |  |
| `cizirti` | Cızırtılı rock kanalı: pasta titredi, krema büyükannenin gözlüğüne! | Crackly rock channel: the cake shook and the cream landed on Grandma's glasses! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1b | `sebil` | Etkilesimli | çocuğun hedefi | -0.50 | -0.27 | 0.98 | görünür (%100) | evet | 272 |
| 1a | `bardak` | SurukleEsya | oyuncu adımı | -1.60 | -0.90 | 0.09 | görünür (%100) | evet | 94 |
| 2,2a | `pasta` | Etkilesimli | çocuğun hedefi | 1.00 | 0.50 | 0.97 | görünür (%100) | evet | 175 |
| 3,3a | `radyo` | Etkilesimli | çocuğun hedefi | -0.10 | 1.99 | 1.14 | görünür (%100) | hayır | 117 |
| G | `kurabiye` | SurukleEsya | gizli çözüm | 1.60 | -1.29 | 0.01 | görünür (%100) | hayır | 59 |
| →1a | `muslukYuvasi` | Yuva | adımın yeri | -0.50 | -0.10 | 0.79 | görünür (%100) | evet | 98 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 1.95, z 0.90; bakış ön-sol (244°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 43° yatay / 43° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.9 m (kuş uçuşu 3.3 m)


---

## Seviye 111 — Işıklı gemisini dolu küvete atacak: saç kurutmanın kablosu hâlâ prizde, suyun dibinde de oyuncak tekne var!

*EN:* He'll throw his light-up ship into the full bathtub: the hair dryer cord is still in the socket, and there's a toy boat at the bottom of the water!

- **Dünya / World:** 3 · **Kimlik:** `D3_111_KuvetKablo` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Fiş çekildi, tekne yüzdü: çocuk güvenli teknesiyle kaptan! / *Unplugged and the boat floated up: the kid is captain of a safe little boat!*

![Seviye 111 kuşbakışı ve oyun kamerası](gorsel/Sv111.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kuvet` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `priz` (dokun/al) «Üçlü prizde saç kurutmanın (sıcak dalga simgeli) fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `kova` | dokun `salter`→`kapali` ⇒ BAŞARI [BEDEL]<br>koy `ordek`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kuvet` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Fiş çekildi! Ama çocuk ışıklı gemiyle küvete yürüyor.» | 2a: `tipa` → `gider` «Tıpayı küvetin dibindeki gidere tak.»<br>2b: `musluk` (dokun/al) «Musluğu aç: oyuncak tekne yüzeye çıksın.» | dokun `kuvet`→`yuzdu` ⇒ durum `ver` | koy `ordek`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kuvet` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Tekne yüzdü! Çocuğa ver.» | 3a: `tekne` → `cocuk` «Plastik tekneyi çocuğa ver.» | koy `tekne`→`cocuk` ⇒ BAŞARI | koy `ordek`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sigorta` | Saç kurutma kablosu suya yaklaştı: sigorta PIT! diye attı, banyo karanlık! | The hair dryer cord got near the water: the fuse went POP and the bathroom is dark! |  |
| `gemi` | Işıklı gemiyi küvete attı: ışıklar söndü, su taştı! | He threw the light-up ship into the bathtub: the lights went out, the water overflowed! |  |
| `karanlik` | Yanlış fiş: banyo lambası söndü, çocuk karanlıkta küvete bastı! | Wrong plug: the bathroom light went out, and the kid stepped into the bathtub in the dark! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3 | `kuvet` | SuKaldirma | çocuğun hedefi | 1.10 | 0.68 | 0.33 | görünür (%100) | evet | 598 |
| 1a | `priz` | Etkilesimli | oyuncu adımı | 0.30 | 1.26 | 0.05 | görünür (%100) | evet | 108 |
| 2a | `tipa` | SurukleEsya | oyuncu adımı | -0.89 | -0.40 | 0.06 | görünür (%100) | evet | 111 |
| 2b | `musluk` | DokunEsya | oyuncu adımı | 1.01 | 1.43 | 0.72 | görünür (%100) | evet | 122 |
| 3a | `tekne` | SurukleEsya | oyuncu adımı | 1.10 | 0.44 | 0.18 | çoğu örtülü (%22) | evet | 89 |
| B | `salter` | DokunEsya | bedelli çözüm | 0.30 | 1.43 | 1.13 | dolap/çekmece içinde | hayır | 61 |
| G | `ordek` | SurukleEsya | gizli çözüm | 0.40 | -0.70 | 0.08 | görünür (%100) | evet | 97 |
| →2a | `gider` | Yuva | adımın yeri | 1.10 | 1.23 | 0.11 | görünür (%100) | evet | 71 |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.60 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -0.77 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `sacKurutma` | SurukleEsya | dikkat dağıtıcı / serbest | 0.37 | 0.76 | 0.14 | görünür (%100) | evet | 157 |
|  | `sigortaKutusu` | Acilir | dikkat dağıtıcı / serbest | 0.30 | 1.43 | 1.20 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -0.40, z -1.00; bakış arka-sağ (42°); ilk hedefe açı 0°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 47° yatay / 49° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.5 m (kuş uçuşu 1.5 m)


---

## Seviye 112 — Final! Yazlık panayırı: süs fenerine asılacak, limonata kulesine çarpacak, sonra kumanda için çite tırmanacak!

*EN:* Finale! The summer fair: the kid will hang on the paper lantern, bump the lemonade tower, then climb the fence for the remote!

- **Dünya / World:** 3 · **Kimlik:** `D3_112_PanayirFinal` · **Tür:** Zincirleme
- **Oda / Room:** Veranda · şekil B (sağ duvarda ahşap bahçe kapısı (kapalı) ve çardağın üstünde hasır örtü) · `Veranda_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Fener havada, kule dengede, tekne telsizle yüzüyor: panayır akşamı kusursuz! / *Lantern up, tower balanced, boat sailing by remote: a perfect fair night!*

![Seviye 112 kuşbakışı ve oyun kamerası](gorsel/Sv112.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `fener` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `makas` (dokun/al) «Masadaki makasla süs fenerinin kurdelesini kes: fener yükselsin.» | dokun `kurdele`→`kesildi` ⇒ durum `kule` | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kule` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Fener havalandı! Şimdi limonata kulesine koşuyor.» | 2a: `kule` (dokun/al) «Limonata kulesine dokun, yeşil ortada dengede tut.» | dokun `kule`→`dengelendi` ⇒ durum `kumanda` | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `tepe3` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Kule dimdik! Son plan: kayıp kumanda için çite tırmanmak!» | 3a: `dedektor` (dokun/al) «Dedektörü kum tepeciklerinde gezdir, kayıp telsiz kumandayı bul.» | dokun `tepe2`→`bulundu` ⇒ durum `frekans` | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `tepe3` hedefine gider; varınca kaza (ağır çekim sayacı) (12 sn) — plan: «Kumanda bulundu! Tekneyi çalıştırmak için kanal lazım.» | 4a: `telsiz` (dokun/al) «Telsiz kumandaya dokun, teknenin kanalını yakala: dalgaları üst üste oturt.» | dokun `telsiz`→`frekansTuttu` ⇒ BAŞARI | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `fener` | Fener kurdelesine asıldı: fener yere, kâğıt ışıklar fincanların içine! | Hung on the lantern ribbon: the lantern fell and the paper lights landed in the cups! |  |
| `kule` | Limonata kulesi devrildi: fincanlar güvertede, limonata her yerde! | The lemonade tower fell: cups on the deck, lemonade everywhere! |  |
| `cit` | Çite tırmandı: süs fincanları sallandı, biri kafasına! | Climbed the fence: the decorative cups wobbled and one hit the kid's head! |  |
| `cizirti` | Yanlış kanal: telsiz cızırdadı, tekne fincan tepsisine daldı! | Wrong channel: the walkie-talkie crackled and the boat dove into the cup tray! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `fener` | Etkilesimli | çocuğun hedefi | -1.39 | 1.80 | 0.23 | görünür (%56) | evet | 564 |
| 1a | `makas` | SurukleEsya | oyuncu adımı | 0.44 | 0.71 | 0.77 | görünür (%100) | evet | 102 |
| 2,2a | `kule` | Etkilesimli | çocuğun hedefi | 0.90 | 0.95 | 1.01 | görünür (%100) | hayır | 155 |
| 3,4 | `tepe3` | DedektorNokta | çocuğun hedefi | 1.74 | -0.00 | 0.09 | görünür (%100) | hayır | 140 |
| 3a | `dedektor` | SurukleEsya | oyuncu adımı | -1.83 | -0.63 | 0.15 | görünür (%100) | evet | 295 |
| 4a | `telsiz` | SurukleEsya | oyuncu adımı | -0.41 | -0.55 | 0.27 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| A | `tepe2` | DedektorNokta | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -0.41 | -0.56 | 0.13 | görünür (%100) | evet | 246 |
| G | `muzikKutusu` | SurukleEsya | gizli çözüm | 1.80 | -1.90 | 0.07 | görünür (%100) | hayır | 80 |
|  | `tekne` | SurukleEsya | dikkat dağıtıcı / serbest | 1.50 | -1.21 | 0.08 | görünür (%100) | hayır | 81 |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.59 | 0.09 | 0.13 | görünür (%100) | evet | 184 |

- **Çocuk başlangıcı:** x -1.60, z -1.30; bakış arka (+z) (3°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 28° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 6.0 m (kuş uçuşu 5.2 m)


---

## Seviye 113 — Gece! Ranzadan inip balkona çıkacak: yıldızlı gece lambasının pili şeffaf kumbaranın içinde!

*EN:* Night! The kid will climb down from the bunk bed and go out to the balcony: the starry night light's battery is inside the clear piggy bank!

- **Dünya / World:** 3 · **Kimlik:** `D3_113_GeceLabirent` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil A (dikdörtgen temel oda) · `CocukOdasi` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Gece lambası yandı, tavan yıldız dolu: çocuk yıldız sayarken uyudu! / *The night light is on and the ceiling is full of stars: the kid fell asleep counting them!*

![Seviye 113 kuşbakışı ve oyun kamerası](gorsel/Sv113.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `pencereKilidi` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `kumbara` (dokun/al) «Dolabın üstündeki şeffaf kumbaraya dokun, eğerek pili labirentten çıkar. Gürültülü bilyeye dikkat!» | dokun `kumbara`→`labirentBitti` ⇒ durum `pil` | koy `kabuk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `pencereKilidi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Pil çıktı! Çocuk balkon kapısının koluna uzanıyor.» | 2a: `pil` → `fenerPil` «Pili yıldızlı gece lambasına tak.»<br>2b: `fener` (dokun/al) «Gece lambasına dokun: tavan yıldızlarla dolsun.» | dokun `fener`→`calisti` ⇒ durum `uyku` | koy `kabuk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `fener` hedefine gider; varınca başarı — plan: «Tavanda yıldızlar! Halıya uzanıp seyrediyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `balkon` | Balkon kapısını açtı: gece kuşlarını kovalarken saksılar devrildi! | Opened the balcony door: chasing night birds, the flower pots tipped over! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `pencereKilidi` | Yuva | çocuğun hedefi | -0.40 | 1.94 | 1.08 | çoğu örtülü (%22) | evet | 70 |
| 1a | `kumbara` | Etkilesimli | oyuncu adımı | 1.40 | 1.71 | 0.58 | görünür (%100) | evet | 72 |
| 2a | `pil` | SurukleEsya | oyuncu adımı | 1.40 | 1.73 | 0.52 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 2b,3 | `fener` | SurukleEsya | çocuğun hedefi | 0.29 | 1.49 | 0.04 | görünür (%100) | evet | 85 |
| G | `kabuk` | SurukleEsya | gizli çözüm | 1.20 | -1.20 | 0.02 | görünür (%100) | hayır | 63 |
| →2a | `fenerPil` | Yuva | adımın yeri | 0.32 | 1.56 | 0.06 | görünür (%100) | evet | 64 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.40 | 1.70 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.40 | 1.70 | 0.19 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.70, z -0.50; bakış arka-sağ (28°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 27° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.9 m (kuş uçuşu 2.4 m)


---

## Seviye 114 — Gece! Büyükanne koltukta uyukluyor: çocuk gıcırtılı ördeği sıkıp radyoyu son ses açacak!

*EN:* Night! Grandma is dozing in the armchair: the kid will squeeze the squeaky duck and blast the radio!

- **Dünya / World:** 3 · **Kimlik:** `D3_114_UyuyanBuyukanne` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~6 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ördek sandıkta, radyoda ninni: büyükanne de çocuk da mışıl mışıl! / *The duck is in the chest and a lullaby is on the radio: Grandma and the kid are fast asleep!*

![Seviye 114 kuşbakışı ve oyun kamerası](gorsel/Sv114.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `ordek` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `ordek` → `sandikIci` «Gıcırtılı ördeği yavaşça açık oyuncak sandığına bırak.»<br>1b: `sandik` (dokun/al) «Sandığın kapağına dokun: kapansın, gıcırtı içeride kalsın.» | koy `ordek`→`sandikKapali` ⇒ durum `radyo` | koy `ayYastigi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `radyo` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Ördek sustu! Şimdi radyoyu açmaya gidiyor.» | 2a: `radyo` (dokun/al) «Radyoda ninni kanalını yakala: dalgaları üst üste oturt. Rock kanalına dikkat!» | dokun `radyo`→`frekansTuttu` ⇒ BAŞARI | koy `ayYastigi`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 5

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `uyandi` | Büyükanne sıçradı: "Bu saatte ne yapıyorsun?" Gece bitti! | Grandma woke with a start: "What are you doing at this hour?" Night over! |  |
| `gicirti` | VIIIK! Ördeği sıktı: büyükannenin örgüsü havaya uçtu! | SQUEAK! Squeezed the duck: Grandma's knitting flew into the air! |  |
| `rock` | Rock kanalı son ses: büyükanne koltuktan fırladı, örgü şişleri havada! | Rock channel at full volume: Grandma jumped out of the armchair, knitting needles flying! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `ordek` | SurukleEsya | çocuğun hedefi | 0.30 | -0.31 | 0.10 | görünür (%100) | evet | 80 |
| 1b | `sandik` | Acilir | oyuncu adımı | -1.65 | 0.20 | 0.42 | görünür (%100) | hayır | 374 |
| 2,2a | `radyo` | Etkilesimli | çocuğun hedefi | 1.89 | -0.40 | 0.65 | görünür (%100) | hayır | 111 |
| G | `ayYastigi` | SurukleEsya | gizli çözüm | 0.86 | -1.37 | 0.15 | görünür (%100) | hayır | 119 |
| →1a | `sandikIci` | Yuva | adımın yeri | -1.70 | 0.20 | 0.06 | görünür (%100) | hayır | 121 |
|  | `havlu` | SurukleEsya | dikkat dağıtıcı / serbest | -0.60 | -1.01 | 0.04 | görünür (%100) | evet | 174 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.90 | -0.45 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.90 | -0.45 | 0.19 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.90, z -1.15; bakış sağ (+x) (69°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 39° yatay / 48° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.2 m (kuş uçuşu 3.2 m)


---

## Seviye 115 — Elektrik kesik! Karanlıktan korkup çit kapısından bahçeye kaçacak!

*EN:* Power cut! Scared of the dark, the kid will run out the garden gate!

- **Dünya / World:** 3 · **Kimlik:** `D3_115_GeceBalina` · **Tür:** Sirali
- **Oda / Room:** Veranda · şekil B (sağ duvarda ahşap bahçe kapısı (kapalı) ve çardağın üstünde hasır örtü) · `Veranda_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~5 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çardak perdesinde dev dost balina: çocuk balinaya el sallıyor! / *A giant friendly whale on the pergola curtain: the kid is waving at it!*

![Seviye 115 kuşbakışı ve oyun kamerası](gorsel/Sv115.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `citKapisi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `fener` (dokun/al) «Fenere dokun: karanlık veranda aydınlansın.» | dokun `fener`→`calisti` ⇒ durum `golge` | koy `ayYastigi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `citKapisi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Işık geldi ama çocuk hâlâ çit kapısına gidiyor!» | 2a: `balina` → `lambaOnu` «Peluş balinayı masadaki gölge lambasının önüne koy: dev dost balina!» | dokun `golgeLambasi`→`golgeAcik` ⇒ BAŞARI | koy `ayYastigi`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kacti` | Karanlıktan korkup çit kapısından bahçeye kaçtı: komşunun köpeği havladı! | Scared of the dark, ran out the garden gate: the neighbor's dog started barking! |  |
| `tirmik` | Tırmığın gölgesi dev pençe oldu: çocuk çığlık atıp hamağa saklandı! | The rake's shadow became a giant claw: the kid screamed and hid in the hammock! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `citKapisi` | Yuva | çocuğun hedefi | 2.15 | -1.20 | 0.00 | görünür (%78) | evet | 170 |
| 1a | `fener` | SurukleEsya | oyuncu adımı | -1.61 | 0.19 | 0.08 | görünür (%100) | hayır | 111 |
| 2a | `balina` | SurukleEsya | oyuncu adımı | 1.01 | -0.48 | 0.12 | görünür (%100) | evet | 118 |
| A | `golgeLambasi` | IsikYansima | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.35 | 0.76 | 0.96 | görünür (%100) | hayır | 134 |
| G | `ayYastigi` | SurukleEsya | gizli çözüm | -2.04 | -0.47 | 0.19 | görünür (%100) | hayır | 163 |
| →2a | `lambaOnu` | Yuva | adımın yeri | 0.35 | 1.05 | 0.77 | görünür (%100) | hayır | 64 |
|  | `tirmik` | SurukleEsya | dikkat dağıtıcı / serbest | -0.83 | 1.66 | 0.07 | görünür (%100) | hayır | 283 |

- **Çocuk başlangıcı:** x -1.45, z -1.45; bakış sağ (+x) (86°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 64° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.9 m (kuş uçuşu 2.9 m)


---

## Seviye 116 — Karanlık! Kumda unuttuğu ışıklı robotu ararken büyükannenin çiçek saksısını devirecek!

*EN:* Darkness! Looking for the light-up robot he left in the sand, he will knock over grandma's flower pot!

- **Dünya / World:** 3 · **Kimlik:** `D3_116_KaranlikKum` · **Tür:** Sirali
- **Oda / Room:** PlajAvlu · şekil A (dikdörtgen temel oda) · `PlajAvlu` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~27 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Robot bulundu: çocuk ışıklı robotuyla kumda yürüyüş yapıyor! / *Robot found: the kid is walking the light-up robot across the sand!*

![Seviye 116 kuşbakışı ve oyun kamerası](gorsel/Sv116.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `fener` (dokun/al) «Fenere dokun: karanlık kumsal aydınlansın.» | dokun `fener`→`calisti` ⇒ durum `kaz` | koy `pusula`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Işık geldi! Çocuk el yordamıyla büyükannenin saksısına gidiyor.» | 2a: `dedektor` (dokun/al) «Dedektörü tepeciklerde gezdir; en hızlı bip eden tepeciğe dokun.» | dokun `tepe3`→`bulundu` ⇒ durum `ver` | koy `pusula`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Işıklı robot kumdan çıktı! Çocuğa ver.» | 3a: `robot` → `cocuk` «Işıklı robotu çocuğa ver.» | koy `robot`→`cocuk` ⇒ BAŞARI | koy `pusula`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `fener` | Saksı devrildi: kumda toprak, yengeç ve kırık çanak parçaları! | The pot toppled: soil, a crab and broken clay all over the sand! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3 | `saksi` | SurukleEsya | çocuğun hedefi | 1.50 | 2.10 | 0.16 | görünür (%100) | evet | 77 |
| 1a | `fener` | SurukleEsya | oyuncu adımı | 0.59 | -1.31 | 0.04 | görünür (%100) | hayır | 100 |
| 2a | `dedektor` | SurukleEsya | oyuncu adımı | -1.63 | 0.57 | 0.11 | görünür (%100) | evet | 227 |
| 3a | `robot` | SurukleEsya | oyuncu adımı | 1.25 | 0.90 | 0.20 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| A | `tepe3` | DedektorNokta | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.24 | 0.89 | 0.09 | görünür (%100) | hayır | 137 |
| G | `pusula` | SurukleEsya | gizli çözüm | -0.54 | -1.71 | 0.13 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.50 | -0.61 | 0.09 | görünür (%100) | evet | 207 |
|  | `tepe2` | DedektorNokta | dikkat dağıtıcı / serbest | -0.55 | -1.71 | 0.09 | görünür (%100) | hayır | 293 |
|  | `tepe4` | DedektorNokta | dikkat dağıtıcı / serbest | 0.34 | 1.95 | 0.09 | görünür (%100) | evet | 155 |

- **Çocuk başlangıcı:** x -2.20, z -1.00; bakış arka-sağ (50°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 27° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.3 m (kuş uçuşu 4.1 m)


---

## Seviye 117 — Delilleri karart! Gece dondurma kaşıklanmış: kırıntılar halıda, tepsi sallanıyor, yüz çikolata; büyükanne 22 saniyede merdivende!

*EN:* Hide the evidence! A midnight ice cream raid: crumbs on the rug, the tray wobbling, a chocolate face; Grandma is on the stairs in 22 seconds!

- **Dünya / World:** 3 · **Kimlik:** `D3_117_GeceDondurma` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** 22 sn (süre bitene kadar kaza olmazsa başarı) · **Hız hedefi (sıralama puanı):** 50 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Tepsi dengede, halı temiz, yüz pırıl pırıl: büyükanne "Uslu torunum!" dedi! / *Tray balanced, rug clean, face spotless: Grandma said "My good grandchild!"*

![Seviye 117 kuşbakışı ve oyun kamerası](gorsel/Sv117.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `tepsi` (dokun/al) «Sallanan dondurma tepsisine dokun, yeşil ortada dengede tut.»<br>1b: `supurge` (dokun/al) «Robot süpürgeye dokun, halıdaki kırıntıları süpür.»<br>1c: `pecete` → `cocuk` «Masadaki peçeteyi çocuğa ver, çikolatalı yüzünü sil.» | koy `pecete`→`cocuk` ⇒ durum `silYuz`<br>dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |
| 2 | `-` hedefine gider; varınca bekler — plan: «Peçeteyi aldı: çikolatalı yüzünü sil!» | 2a: `yuz` (dokun/al) «Açılan pencerede çocuğun çikolatalı yüzünü parmağınla sil.» | dokun `yuz`→`silindi` ⇒ durum `son`<br>dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |
| 3 | `-` hedefine gider; varınca bekler — plan: «Yüz tertemiz! Kalan delilleri kaldır.» | 3a: `tepsi` (dokun/al) «Sallanan dondurma tepsisine dokun, yeşil ortada dengede tut.»<br>3b: `supurge` (dokun/al) «Robot süpürgeye dokun, halıdaki kırıntıları süpür.» | dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 6

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `anneGordu` | Büyükanne merdivende: dondurma lekesi, kırıntı, çikolatalı surat… yakalandık! | Grandma's on the stairs: ice cream stains, crumbs, a chocolate face... caught! |  |
| `carpti` | Bam! Süpürge çocuğa çarptı: dondurma kâsesi halıya! | Bam! The vacuum bumped into the kid: the ice cream bowl hit the rug! |  |
| `devrildi` | Tepsi devrildi: eriyen dondurma halıda göl oldu! | The tray fell: melting ice cream made a lake on the rug! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a,3a | `tepsi` | Etkilesimli | oyuncu adımı | -0.60 | -0.40 | 0.97 | görünür (%100) | evet | 250 |
| 1b,3b,G | `supurge` | RobotSupurge | gizli çözüm | 1.60 | -1.60 | 0.06 | görünür (%100) | hayır | 155 |
| 1c | `pecete` | SurukleEsya | oyuncu adımı | -0.88 | -0.56 | 0.79 | görünür (%100) | evet | 119 |
| A | `kosul` | KosulBirlestir | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.00 | 0.00 | 0.00 | örtülü | evet | 0 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.60 | 0.80 | 0.16 | görünür (%100) | evet | 196 |

- **Çocuk başlangıcı:** x -1.30, z 0.40; bakış arka-sol (300°); ilk hedefe açı -1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 31° yatay / 33° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.6, z 0.8)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 118 — Gece! Kurabiye dolabına tırmanıyor; veranda kapısı aralık, anahtar verandadaki su kovasının dibinde!

*EN:* Night! Climbing to the cookie cupboard; the porch door is ajar and the key is at the bottom of the water bucket on the porch!

- **Dünya / World:** 3 · **Kimlik:** `D3_118_GeceSuKilit` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~21 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kapı kilitli, sıcak süt kokusu: çocuk kupasını alıp esneye esneye yatağa! / *Door locked, warm milk smell: the kid takes the mug and yawns off to bed!*

![Seviye 118 kuşbakışı ve oyun kamerası](gorsel/Sv118.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `dolap` hedefine gider; varınca kaza (ağır çekim sayacı) (24 sn) | 1a: `tipa` → `gider` «KAM 2 ile verandaya geç, tıpayı derin kovanın giderine tak.»<br>1b: `musluk` (dokun/al) «Musluğu aç: anahtar suyla yüzsün.» | dokun `suKovasi`→`yuzdu` ⇒ durum `kilit` | dokun `radyo`→`frekansTuttu` ⇒ BAŞARI [GİZLİ] |
| 2 | `dolap` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Anahtar yüzdü! Çocuk dolabın kapağını açtı bile.» | 2a: `anahtar` → `kapiKilidi` «Anahtarı mutfaktaki veranda kapısının kilidine tak.» | koy `anahtar`→`kapiKilidi` ⇒ durum `koku` | dokun `radyo`→`frekansTuttu` ⇒ BAŞARI [GİZLİ] |
| 3 | `dolap` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Kapı kilitli! Ama kurabiye kavanozu hâlâ dolapta.» | 3a: `kupa` → `vantilatorOnu` «Sıcak süt kupasını vantilatörün önüne koy: koku yayılsın.» | dokun `koku`→`kokuCekti` ⇒ durum `uyku` | dokun `radyo`→`frekansTuttu` ⇒ BAŞARI [GİZLİ] |
| 4 | `kupa` hedefine gider; varınca başarı — plan: «Sıcak süt kokusu! Kupasını alıp esniyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kurabiye` | Dolaba tırmandı: kurabiye kavanozu devrildi, mutfak su ve kırıntı! | Climbed the cupboard: the cookie jar tipped over, the kitchen is water and crumbs! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3 | `dolap` | Yuva | çocuğun hedefi | -0.10 | 2.03 | 0.95 | dolap/çekmece içinde | evet | 102 |
| 1a | `tipa` | SurukleEsya | oyuncu adımı | 5.61 | -0.30 | 0.06 | görünür (%100) (KAM 2) | evet (KAM 2) | 104 |
| 1b | `musluk` | DokunEsya | oyuncu adımı | 6.21 | 1.43 | 0.68 | görünür (%100) (KAM 2) | evet (KAM 2) | 135 |
| 2a | `anahtar` | SurukleEsya | oyuncu adımı | 6.29 | 1.19 | 0.04 | saklı (suKovasi/Govde içinde/altında; açılınca/kaldırılınca görünür) | evet (KAM 2) | 66 |
| 3a,4 | `kupa` | SurukleEsya | çocuğun hedefi | -0.30 | -0.20 | 0.83 | görünür (%100) | evet | 83 |
| A | `suKovasi` | SuKaldirma | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 6.30 | 1.20 | 0.29 | görünür (%100) (KAM 2) | evet (KAM 2) | 233 |
| G | `radyo` | Etkilesimli | gizli çözüm | -1.10 | 1.89 | 1.16 | görünür (%100) | hayır | 129 |
| →1a | `gider` | Yuva | adımın yeri | 6.30 | 1.20 | 0.04 | görünür (%100) (KAM 2) | evet (KAM 2) | 78 |
| →2a | `kapiKilidi` | Yuva | adımın yeri | 2.16 | -1.40 | 1.20 | görünür (%100) | hayır | 66 |
| →3a | `vantilatorOnu` | Yuva | adımın yeri | 1.40 | -0.73 | 0.01 | görünür (%100) | hayır | 73 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `vantilator` | KokuBulutu | dikkat dağıtıcı / serbest | 1.30 | -1.01 | 0.17 | görünür (%100) | hayır | 121 |

- **Çocuk başlangıcı:** x -1.05, z -1.35; bakış arka (+z) (16°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 36° yatay / 39° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (VERANDA · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.8 m (kuş uçuşu 3.7 m)


---

## Seviye 119 — Gece! Kovada köpük fırtınası başlatıp çamaşır makinesindeki makasla kâğıt gemi kesecek!

*EN:* Night! He will start a foam storm in the bucket and cut paper boats with the scissors in the washing machine!

- **Dünya / World:** 3 · **Kimlik:** `D3_119_GeceDenizalti` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil D (çamaşır/havlu nişi (sağ duvar arka parçası dışa, raf dolabı + bitki)) · `Banyo_D` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 43 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~18 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ayna silindi, dolap kilitli, denizaltı yüzdü: çocuk denizaltısıyla uykuya! / *Mirror wiped, cabinet locked, submarine floating: the kid goes to sleep with the submarine!*

![Seviye 119 kuşbakışı ve oyun kamerası](gorsel/Sv119.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `buharliAyna` (dokun/al) «Buğulu aynayı parmağınla sil, altındaki kilit ayarını gör.» | dokun `buharliAyna`→`buharSilindi` ⇒ durum `kadran` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Ayna silindi! Çocuk çamaşır makinesinin kapağına uzanıyor.» | 2a: `camasirMakinesi` (dokun/al) «Çamaşır makinesinin kilit kadranını aynada gördüğün ayara çevir.» | dokun `makineKilit`→`kilitlendi` ⇒ durum `kova` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `suKovasi` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Makine kilitli! Şimdi kovada köpük fırtınası çıkaracak.» | 3a: `tipa` → `gider` «Tıpayı kovanın dibindeki gidere tak.»<br>3b: `musluk` (dokun/al) «Musluğu aç: oyuncak denizaltı yüzeye çıksın.» | dokun `suKovasi`→`yuzdu` ⇒ durum `ver` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `suKovasi` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Denizaltı yüzdü! Çocuğa ver.» | 4a: `tekne` → `cocuk` «Oyuncak denizaltıyı çocuğa ver.» | koy `tekne`→`cocuk` ⇒ BAŞARI | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `makas` | Makinedeki makası kaptı: havlular kâğıt gemi oldu, banyo su içinde! | He grabbed the scissors from the machine: towels became paper boats, the bathroom is soaked! |  |
| `kopuk` | Yanlış ayar: makinenin kapağı fırladı, şampuanlar kovaya! | Wrong setting: the machine door flew open, shampoo into the bucket! |  |
| `kopukKova` | Kovaya şampuan döktü: banyo köpük denizi, ayna yine buğulu! | Poured shampoo into the bucket: the bathroom is a sea of foam and the mirror is foggy again! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2a | `camasirMakinesi` | Etkilesimli | çocuğun hedefi | 0.65 | 0.96 | 0.41 | görünür (%100) | evet | 393 |
| 1a | `buharliAyna` | Etkilesimli | oyuncu adımı | -0.50 | 1.47 | 1.32 | görünür (%100) | hayır | 317 |
| 3,4 | `suKovasi` | SuKaldirma | çocuğun hedefi | -1.05 | 0.30 | 0.29 | görünür (%100) | hayır | 318 |
| 3a | `tipa` | SurukleEsya | oyuncu adımı | 0.71 | -0.50 | 0.06 | görünür (%100) | evet | 88 |
| 3b | `musluk` | DokunEsya | oyuncu adımı | -1.51 | 0.39 | 0.68 | görünür (%44) | hayır | 199 |
| 4a | `tekne` | SurukleEsya | oyuncu adımı | -1.05 | 0.29 | 0.11 | çoğu örtülü (%11) | hayır | 118 |
| G | `havlu` | SurukleEsya | gizli çözüm | 0.13 | -0.84 | 0.09 | görünür (%100) | evet | 206 |
| →3a | `gider` | Yuva | adımın yeri | -1.05 | 0.30 | 0.04 | görünür (%100) | hayır | 103 |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.50 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -0.67 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `makineKapagi` | DokunEsya | dikkat dağıtıcı / serbest | 0.42 | 0.68 | 0.38 | görünür (%100) | evet | 170 |

- **Çocuk başlangıcı:** x 0.00, z -1.05; bakış arka (+z) (16°); ilk hedefe açı 1°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 57° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.3 m (kuş uçuşu 2.3 m)


---

## Seviye 120 — DÜNYA 3 FİNALİ! Tatilin son gecesi: hatıra kavanozları sallanıyor, kumsal kapısı açık, büyükanne salonda uyukluyor!

*EN:* WORLD 3 FINALE! The last night of the holiday: the souvenir jars are wobbling, the beach gate is open and Grandma is dozing in the living room!

- **Dünya / World:** 3 · **Kimlik:** `D3_120_TatilFinal` · **Tür:** Zincirleme
- **Oda / Room:** Veranda · şekil B (sağ duvarda ahşap bahçe kapısı (kapalı) ve çardağın üstünde hasır örtü) · `Veranda_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 57 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~17 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kavanozlar dengede, kapı kilitli, duvarda dev balina, radyoda ninni: tatilin en güzel gecesi! / *Jars balanced, door locked, a giant whale on the wall, a lullaby on the radio: the best night of the holiday!*

![Seviye 120 kuşbakışı ve oyun kamerası](gorsel/Sv120.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kavanoz` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `kavanoz` (dokun/al) «Hatıra kavanozlarına dokun, yeşil ortada dengede tut.» | dokun `kavanoz`→`dengelendi` ⇒ durum `kapi` | - |
| 2 | `kumsalKapisi` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kavanozlar dengede! Şimdi kumsal kapısına yürüyor.» | 2a: `dedektor` (dokun/al) «Dedektörü tepeciklerde gezdir, kumdaki tıpayı bul.»<br>2b: `tipa` → `gider` «Tıpayı kovanın dibindeki gidere tak.»<br>2c: `musluk` (dokun/al) «Musluğu aç: anahtar yüzsün.» | dokun `suKovasi`→`yuzdu` ⇒ durum `kilit` | - |
| 3 | `kumsalKapisi` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Anahtar yüzdü! Kapıyı açmak üzere!» | 3a: `anahtar` → `kapiKilidi` «Anahtarı veranda kapısının kilidine tak.» | koy `anahtar`→`kapiKilidi` ⇒ durum `golge` | - |
| 4 | `buyukanne` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Kapı kilitli! Çocuk salona süzülüyor: büyükanneyi uyandıracak!» | 4a: `balina` → `lambaOnu` «KAM 2 ile salona geç, peluş balinayı gölge lambasının önüne koy.» | dokun `golgeLambasi`→`golgeAcik` ⇒ durum `ninni` | koy `album`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 5 | `buyukanne` hedefine gider; varınca kaza (ağır çekim sayacı) (12 sn) — plan: «Duvarda dev balina! Son adım: ninni.» | 5a: `radyo` (dokun/al) «Radyoda ninni kanalını yakala: dalgaları üst üste oturt.» | dokun `radyo`→`frekansTuttu` ⇒ BAŞARI | koy `album`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 7

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kavanoz` | Hatıra kavanozları devrildi: deniz kabukları ve kum güvertede! | The souvenir jars fell: seashells and sand all over the deck! |  |
| `kumsal` | Kumsal kapısından kaçtı: gece denizinde kum kovasıyla dalga kovalıyor! | Slipped out the beach gate: chasing waves in the night sea with a sand bucket! |  |
| `firar` | Büyükannenin dizine tırmandı: büyükanne uyandı, tatilin son gecesi bitti! | Climbed onto Grandma's lap: Grandma woke up, the last night of the holiday is over! |  |
| `uyandi` | Büyükanne uyandı: "Bu saatte ne arıyorsunuz?" Final bitti! | Grandma woke up: "What are you looking for at this hour?" Finale over! |  |
| `cizirti` | Cızırtılı kanal: büyükanne yerinden sıçradı! | Crackly channel: Grandma jumped in her seat! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `kavanoz` | Etkilesimli | çocuğun hedefi | 0.35 | 0.75 | 1.01 | görünür (%100) | evet | 173 |
| 2,3 | `kumsalKapisi` | Yuva | çocuğun hedefi | 2.15 | -1.20 | 0.00 | görünür (%78) | hayır | 170 |
| 2a | `dedektor` | SurukleEsya | oyuncu adımı | -1.83 | -0.46 | 0.15 | görünür (%100) | evet | 295 |
| 2b | `tipa` | SurukleEsya | oyuncu adımı | -0.59 | -0.50 | 0.15 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 2c | `musluk` | DokunEsya | oyuncu adımı | -0.29 | 2.43 | 0.70 | görünür (%100) | evet | 88 |
| 3a | `anahtar` | SurukleEsya | oyuncu adımı | -0.21 | 2.09 | 0.08 | saklı (suKovasi/Govde içinde/altında; açılınca/kaldırılınca görünür) | evet | 46 |
| 4,5 | `buyukanne` | GurultuBari | çocuğun hedefi | 6.89 | 0.69 | 0.84 | görünür (%100) (KAM 2) | evet (KAM 2) | 744 |
| 4a | `balina` | SurukleEsya | oyuncu adımı | 5.51 | -0.58 | 0.08 | görünür (%100) (KAM 2) | evet (KAM 2) | 206 |
| 5a | `radyo` | Etkilesimli | oyuncu adımı | 6.20 | 1.29 | 0.65 | görünür (%100) (KAM 2) | evet (KAM 2) | 159 |
| A | `golgeLambasi` | IsikYansima | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 5.60 | 0.91 | 0.20 | görünür (%100) (KAM 2) | evet (KAM 2) | 179 |
| A | `suKovasi` | SuKaldirma | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -0.20 | 2.10 | 0.33 | görünür (%100) | evet | 159 |
| G | `album` | SurukleEsya | gizli çözüm | 6.15 | -1.00 | 0.03 | görünür (%100) (KAM 2) | hayır (KAM 2) | 200 |
| →2b | `gider` | Yuva | adımın yeri | -0.20 | 2.10 | 0.07 | görünür (%100) | evet | 54 |
| →3a | `kapiKilidi` | Yuva | adımın yeri | -0.82 | 2.44 | 0.95 | görünür (%100) | evet | 57 |
| →4a | `lambaOnu` | Yuva | adımın yeri | 5.60 | 1.20 | 0.01 | görünür (%100) (KAM 2) | evet (KAM 2) | 83 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 6.20 | 1.25 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 6.20 | 1.25 | 0.19 | ölçülmedi | - | - |
|  | `tepe1` | DedektorNokta | dikkat dağıtıcı / serbest | -1.59 | 0.09 | 0.13 | görünür (%100) | evet | 184 |
|  | `tepe2` | DedektorNokta | dikkat dağıtıcı / serbest | -0.61 | -0.51 | 0.13 | görünür (%100) | evet | 252 |
|  | `tepe3` | DedektorNokta | dikkat dağıtıcı / serbest | 1.74 | -0.20 | 0.09 | görünür (%100) | hayır | 142 |

- **Çocuk başlangıcı:** x -1.90, z -1.00; bakış arka-sağ (52°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 32° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (YAZLIK SALON · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 6.3 m (kuş uçuşu 4.8 m)

