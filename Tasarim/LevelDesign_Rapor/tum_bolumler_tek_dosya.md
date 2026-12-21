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

