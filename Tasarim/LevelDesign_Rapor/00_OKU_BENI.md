# Mischief at Home — Level Design Rapor Paketi

Bu klasör, oyunu hiç görmemiş bir değerlendiricinin (insan ya da yapay zekâ) 120 bölümün **level design**'ını yorumlayabilmesi için hazırlandı. Puan veya tasarımcı yorumu içermez; yalnız oyunun kuralları ve her bölümün ölçülmüş verisi vardır.

**Yeniden üretme** (bölümler değişince, proje kökünden):
1. Unity'de menü **Yaramaz → Denetim → Kuşbakışı sayfaları** (Play'e girer, 120 bölümü kurar, `MischiefAtHome_Derleme/Kontrol/kusbakisi/` altına `kb_###.json/png`, `kam_###.png` yazar; denetim: `Loglar/KusBakisi.txt`).
2. `python -I Araclar/KusBakisi/sayfa.py <kusbakisi_klasoru> <cikis_klasoru>` (çizimli görseller ve dünya sayfaları).
3. `python -I Araclar/KusBakisi/rapor.py <kusbakisi_klasoru> <cikis_klasoru> [regresyon.txt…]` (bu klasör).

## Oyun nedir
- **Mobil (dikey ekran), fizik tabanlı bulmaca.** 2–3 yaşında afacan bir çocuk her bölümde bir **yaramazlık planı** kurar (vazoyu devirmek, unu dökmek, prize çatal sokmak…). Başının üstündeki düşünce balonu ve üstteki plan kartı planı gösterir.
- **Oyuncu çocuğa dokunmaz.** Evdeki eşyaları kullanarak çocuğu yönlendirir, dikkatini dağıtır ya da tehlikeyi kaldırır; amaç **kazayı önleyip yaramazlık planını zararsız bitirmek**.
- **Kamera:** odanın üst köşesindeki **sabit ev güvenlik kamerası**. Oyuncu kamerayı yatayda ±55° (bölüme göre) ve dikeyde 8–62° arasında çevirebilir, 2×'e kadar yakınlaştırabilir; konumu değişmez. Bazı bölümlerde **KAM 2** düğmesiyle ikinci kameraya (yan oda) geçilir. Gece bölümlerinde görüntü gri **kızılötesi gece görüşüdür**; karanlık bölümlerde yalnız ışıklı yer görünür/dokunulur.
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
- **Akvaryum** — Akvaryum / *Aquarium*
- **CamurBirikintisi** — Çamur birikintisi (çocuğun hedefi) / *Mud puddle (child's target)*
- **DedektorNokta** — Dedektör noktası: metal dedektörüyle taranır, dokununca açılır / *Detector spot: scanned with the metal detector, tap to dig/open*
- **DokunEsya** — Dokunulur eşya: dokununca çalışır (radyo, lamba, priz, vana…) / *Tap item: tap to operate (radio, lamp, socket, valve…)*
- **DuvarSaati** — Duvar saati: kolları çevrilir / *Wall clock: hands can be turned*
- **Etkilesimli** — Etkileşimli nokta: çocuğun hedefi ya da adı geçen sabit eşya / *Interactive spot: the child's target or a named fixed object*
- **GurultuBari** — Gürültü barı: uyuyan kişi uyanmasın diye ses sınırı / *Noise bar: keep noise below the limit so the sleeper doesn't wake*
- **Hayvan** — Hayvan (kedi/köpek): oyuncağa ya da mamaya yönlendirilir / *Animal (cat/dog): can be lured with a toy or food*
- **IsikYansima** — Işık yansıması / gölge tiyatrosu / *Light reflection / shadow theatre*
- **KokuBulutu** — Koku bulutu: koku kaynağı vantilatör önüne konunca oluşur / *Smell cloud: appears when a smell source is put in front of a fan*
- **Ortu** — Örtü: çekilir/serilir / *Cloth/cover: can be pulled/spread*
- **RobotSupurge** — Robot süpürge: dokununca joystick ile sürülür / *Robot vacuum: tap, then drive with a joystick*
- **SepetYakala** — Sepetle yakala (bonus): düşen eşyalar sepetle tutulur / *Catch with a basket (bonus): catch falling items*
- **SuKaldirma** — Su kaldırma: tıpa tak, su doldur; dipteki eşya yüzer / *Buoyancy: plug the drain, fill with water; the item at the bottom floats up*
- **SurukleEsya** — Sürüklenir eşya: tutup taşınır, yuvaya/çocuğa/yere bırakılır / *Draggable item: pick up, carry, drop into a slot / onto the child / the floor*
- **Televizyon** — Televizyon: açılır, kanal değişir / *TV: switch on, change channel*
- **Yuva** — Yuva: eşyanın bırakılacağı yer (raf, sepet, masa üstü) / *Slot: a place where an item can be dropped (shelf, basket, table top)*

## Oda şekilleri
Her oda tipinin (Salon, Mutfak, Çocuk odası, Koridor, Banyo, Bahçe, Ebeveyn odası; Dünya 2/3'te kiler, balkon, veranda, plaj vb. de) dört şekli vardır: **A** dikdörtgen temel; **B/C/D** varyantlar — L tipi (köşe içeri girer), köşesi kesik (pah), cumba/niş/kiler (dışa cep), ada tezgâh, kahvaltı barı, merdiven, cam duşakabin, spa platformu, pergola gibi. L ve kesik şekiller içe açılır (oda köşesi içeri girer). Her bölüm dosyasında şeklin açıklaması yazar. Koordinatlar metre: **x sağ, z arka duvara doğru (+z arka), y yukarı.**

## Görsel lejantı (her bölümde tek görsel: solda kuşbakışı, sağda oyun kamerası)
- Sol: odanın tepeden ortografik görüntüsü (tavan 2,3 m'de kesilir). Gece bölümlerinde bu görüntü için ışık gündüze çekilir.
- **Kırmızı rozet 1, 2, 3…** = ana yoldaki **durum hedefi** (çocuğun sırayla gittiği yer).
- **Mavi rozet 1a, 1b…** = oyuncunun o durumda yapacağı **adımlar** (eşya); **yeşil-turkuaz →1a** = o adımın **yeri** (eşyanın bırakılacağı/kullanılacağı yer).
- **Mor G** = gizli çözüm eşyası; **turuncu B** = bedelli çözüm eşyası; **gri** = dikkat dağıtıcı / serbest eşya.
- **Pembe Ç + ok** = çocuğun başlangıcı ve bakış yönü. **Kahve kare** = hayvan, **mor kare** = kişi (ok = bakış).
- **Mavi çizgi** = çocuğun yürüme rotası (başlangıç → sırayla durum hedefleri, yürünür zeminde).
- **Sarı yelpaze** = oyun kamerasının ilk görüş alanının zemine izdüşümü; **K** kamera, **K2** ikinci kamera. **Soluk yeşil** = çocuğun yürüyebildiği zemin. **Kırmızı X** = kameradan görünmüyor (ölçüm). **Turuncu kesik çizgi** = yan oda. **ANNE** = annenin gireceği kapı. Sol altta 1 m ölçek çubuğu.
- Sağ: oyun kamerasının bölüm başındaki görüntüsü (dikey telefon, 9:19,5).

## Dünyalar ve zorluk eğrisi
- **Dünya 1 "Ev Macerası" (Seviye 1–40):** tek ev, 5 bölüm × 8 seviye; 1–10 öğretim bölgesi (tek adımdan 2–3 adıma), gece bölümleri sonda (33–40), her 8'lik grubun sonu final.
- **Dünya 2 "Büyük Kaçış" (41–80):** yeni odalar (balkon, kiler, ebeveyn odası, çatı…), iki odalı bölümler (KAM 2), yeni mekanikler (koku bulutu, kablo, priz, vana…), 3–4 adımlı zincirler.
- **Dünya 3 "Kumsal Firarı" (81–120):** yazlık ev, veranda, plaj; su kaldırma, dedektör, ışık yansıması; en uzun zincirler ve gece finalleri.
- Her 10'luk paketin sonu genelde "Final" (birden çok durum), aralarda Bonus ve Ters Gün bölümleri.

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
- `D1/Sv01.md … D3/Sv120.md` — bölüm başına tam veri; `gorsel/Sv##.jpg` — bölüm görseli.
- `tum_bolumler.json` — aynı veri makine okunur.
- `tum_bolumler_tek_dosya.md` — bu dosya + 120 bölüm tek dosyada; `d1_tek.md`, `d2_tek.md`, `d3_tek.md` — dünya başına.

---

# Mischief at Home — Level Design Report Pack (English copy)

This folder lets a reviewer who has never seen the game (human or AI) assess the **level design** of all 120 levels. It contains no scores or designer opinions — only the game rules and measured data per level. Per-level files are written in Turkish; field names are explained here.

**Regenerate** (from the project root): Unity menu **Yaramaz → Denetim → Kuşbakışı sayfaları**, then `python -I Araclar/KusBakisi/sayfa.py <kb_dir> <out_dir>` and `python -I Araclar/KusBakisi/rapor.py <kb_dir> <out_dir> [regression.txt…]`.

## The game
- **Mobile (portrait) physics puzzle.** A 2–3 year-old toddler hatches a **mischief plan** each level (knock over a vase, spill flour, poke a fork into a socket…), shown by a thought bubble and a plan card.
- **The player never touches the child.** They use household items to redirect, distract or remove the danger; the goal is to **prevent the accident and end the plan harmlessly**.
- **Camera:** a **fixed home security camera** in the room's upper corner. The player can pan about ±55° horizontally and 8–62° vertically, zoom up to 2×; the camera never moves. Some levels have a **CAM 2** button (second camera, side room). Night levels use grey **infrared night vision**; in dark levels only lit areas are visible/touchable.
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

## Legend (one image per level: top view left, game camera right)
- **Red 1, 2, 3…** = state targets on the main path (where the child goes, in order). **Blue 1a, 1b…** = player steps (items) in that state; **teal →1a** = the step's destination. **Purple G** = secret-solution item; **orange B** = costly-solution item; **grey** = distractor/free item.
- **Pink Ç + arrow** = child start and facing. **Brown square** = animal, **purple square** = person. **Blue line** = child's walking route through the targets. **Yellow fan** = camera's initial view projected on the floor; **K** camera, **K2** second camera. **Faint green** = walkable floor. **Red X** = not visible from the camera (measured). **Orange dashed** = side room. **ANNE** = the door mom enters. Bottom-left: 1 m scale bar.
- Coordinates in metres: **x right, z towards the back wall (+z back), y up.**

## Per-level file fields
Header (world, room + shape A–D, day/night, mom timer, speed target, new mechanic, automated solve time) · goal text TR/EN · **Steps table** (state #, what the child does, player steps with hint text, correct result, alternative/secret/cost/early transitions) · **Accidents** · **Interactive items** (label = image label, id, type, role, x/z/y, visibility from the camera measured with 9 rays against visual meshes, in first frame, on-screen size in px at 1080×1920) · child start and facing · camera · people/animals · child's route length.

## World structure and difficulty curve
World 1 "House Adventure" (1–40, onboarding 1–10, night levels 33–40), World 2 "Great Escape" (41–80, new rooms, two-room levels, 3–4 step chains), World 3 "Beach Getaway" (81–120, summer house/beach, buoyancy, detector, light reflection; longest chains). Each 10-level pack usually ends with a "Final"; Bonus and Reverse Day levels are mixed in.

## Questions for the reviewer
For each level: (1) **Readability** — are the child's target and the player's step clear at a glance, visible and big enough? (2) **Flow** — is walking/dragging between steps sensible, any needless long paths or backtracking; is the child's start sensible? (3) **Room use** — items piled in one corner, empty space, meaningful use of the room shape? (4) **Curiosity** — are secret solutions and distractors interesting and fair? (5) **Difficulty** — right for its place in the world? (6) **Suggestion** — at most 2 concrete fixes.

**Expected answer format** (one row per level, scores 1–5):

| level | readability | flow | room use | curiosity | difficulty | suggestion |
|---|---|---|---|---|---|---|
| 12 | 4 | 3 | 4 | 2 | 3 | move the ladle to the left of the counter; add a hint object for the secret |
