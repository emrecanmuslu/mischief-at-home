# Mischief at Home — Mağaza konumlandırması (2026-12-22)

Kaynaklar: `GDD.md`, `CLAUDE.md`, `Tasarim/Yayin_Listesi.md`, `Tasarim/Yaramazlik_Kutuphanesi.md`, `Tasarim/Meta_Ev_Plani.md`, Dünya 2–3 planları, `Arayuz.csv` (oyundaki adlar), eski mağaza paketi `Tasarim/Magaza/` (2026-12-14, 40 seviyelik sürüme göre yazılmış) ve web araştırması (en altta).

## 1. Tek cümle

**Minik bir yaramazın planını bozan görünmez elsin: ev kamerasından izlenen, gerçek fizikli, komik 3B zekâ bulmacası; kazandığın yıldızlarla kendi evini döşersin.**

## 2. Hedef kitle

| Katman | Kim | Neden gelir | Sayfada ona söylenen |
|---|---|---|---|
| Asıl | 18–45 yaş casual bulmaca oyuncusu (Brain Test / tricky story / kaçış odası kitlesi) | "Ters köşe" çözüm, kısa seviye, tek el | zekâ, mantık, gizli çözüm, zincirleme bulmaca |
| Güçlü ikinci | 25–40 yaş ebeveynler (özellikle anneler), yeğen/kardeş büyütenler | "Bunu ben de yaşadım" mizahı | priz-çatal, ruj-duvar, un bulutu; "Bunu da nereden buldu?" |
| Üçüncü | Cozy / dekorasyon sevenler | Keçe görünüm, Evim (6 oda), albüm | sıcacık 3B odalar, evini döşe |
| Yan | Aileyle birlikte oynayanlar | Şiddetsiz, kimse incinmez | "Kimse incinmez; yalnız gururun" |

Ton: yetişkine seslenen sıcak mizah. Çocuğa "sen" diye seslenen, "çocuklar için" diyen ya da oyuncak reklamı gibi duran hiçbir cümle yok.

## 3. Kategori kararı (kullanıcı, 2026-12-22)

- **Genel kategori, Bulmaca.** App Store: Oyunlar › Bulmaca (ikinci tür Basit Eğlence). Play: Bulmaca. Kids kategorisi ve Families programı seçilmez.
- **Hedef kitle karma;** oyunda tarafsız yaş ekranı var. ABD ilk sürümde açık.
- **Derecelendirme anketi:** "seyrek ve hafif çizgi şiddet" işaretlenir (komik kazalar). Sonucu mağaza hesaplar; App Store'da 4+ üstü bir basamak, Play'de IARC'ın genel kitle basamağı beklenir (tahmin, anket sonucunda görülür).
- **Reklam ve satın alma bildirimi** her açıklamanın son satırı olarak duruyor.

Genel kategoride metnin uyduğu kurallar:

- **"Çocuklar için / for kids"** yok; metin çocuğu asıl kitle gibi göstermiyor (Apple 2.3.8 ve 5.1.4). "kid" yalnız oyundaki karakteri anlatır; anahtar sözcük alanında ve Play başlığı/kısa açıklamasında çocuk, bebek, anne, baba sözcükleri ve karşılıkları hiç yok (Google, mağaza metni çocuğu hedefliyorsa hedef kitle değerlendirmesini değiştirebilir).
- **"Ücretsiz / free"**, fiyat, indirim, "hemen indir", "satın al" çağrısı yok; yıldız "kazanılır" ve "harcanır", mağaza ve teklif anlatılmaz.
- Sıralama iddiası ("en iyi", "#1"), ödül, emoji, tamamı büyük harf sözcük yok.

## 4. Rakip mağaza sayfalarından çıkan kalıplar

Bakılan sayfalar: Brain Test: Tricky Puzzles, Brain Test 2: Tricky Stories, Tricky Prank: Annoying Quest, Prank Master 3D, Parenting Choices, Save the Girl / Save the Boy / Save the baby türevleri, Prank Puzzle Tricky Party, Trick Your Brain. (Görsel kalıplar için ayrıca eski plan: `Tasarim/Magaza/ekran_goruntusu_plani.md` §1, 16 oyun.)

| # | Kalıp | Örnek | Bizde |
|---|---|---|---|
| 1 | **Ad = marka + iki noktadan sonra tür sözcüğü.** "Tricky", "Puzzle", "Brain", "Prank", "Quest" adın içinde | "Brain Test: Tricky Puzzles", "Tricky Prank: Annoying Quest", "Save the Boy: Rescue Puzzle" | "Mischief at Home: Brain Puzzle" / "…: Zeka Oyunu" (marka başta, tür sözcüğü sonda) |
| 2 | **Alt başlık bir meydan okuma ya da emir**, 3–6 sözcük | "Can you solve them all?", "Play tricks on your friends", "How to raise a baby right" | "Funny & tricky: stop the kid!" |
| 3 | **İlk cümle türü ve hissi birlikte söyler**; ikinci cümle "kutunun dışında düşün" | Brain Test: "fun and addictive puzzle game filled with tricky brain teasers…" | Biz kancayı sahneyle açıyoruz (salondaki minik dahi), tür cümlesi 3. paragrafta; rakiplerden ayrışır ama tür sözcükleri ilk 300 karakterde |
| 4 | **Kısa madde listesi (4–8 madde), her madde tek fayda** | Brain Test 8 madde ("Helpful hints", "at your own pace"); Prank Master 4 madde | 9 madde, her biri somut içerik (alet, seviye türü, sayı) |
| 5 | **"Fun for the whole family" + "simple gameplay"** hemen hepsinde | Prank Master, Parenting Choices | "Kimse incinmez", "tek el, bir iki dakikalık seviye" |
| 6 | **Sayı iddiası az ve belirsiz** ("many levels"); güncellemede "20/104 new levels" | Tricky Prank, Brain Test sürüm notu | Net sayı veriyoruz: 3 dünya, 120 seviye (yayındaki içerikle eşleşmeli) |
| 7 | **Emoji yok, madde imi "●"**; tek büyük harfli başlık "FEATURES" | Brain Test | Emoji yok, "•"; başlıklar normal yazım (Play büyük harf kuralı) |
| 8 | **Yaş derecesi 4+ ile 13+ arası dağınık**; şaka/ebeveynlik temalı olanlar 12–13+ | Prank Master 13+, Parenting Choices 13+, Tricky Prank 4+ | Şiddet yok; anket dürüst doldurulunca 4+/9+ beklenir |
| 9 | **En sık şikâyet: reklam yoğunluğu ve saçma çözümler** (yorumlarda) | Save the Girl, Save the baby | "Can yok, bekleme yok", "adım adım ipucu", "gerçek fizik" ile cevap |
| 10 | **"Save / stop / prank" oyunları 2B, tek ekran, seçmeli**; ev ve ebeveyn teması var ama 3B oda ve fizik yok | Parenting Choices (2 seçenek), Prank Master (seçim) | Asıl farkımız: 3B oda, serbest sürükleme, fizik, meta ev |

Çıkarım: tür sözcükleri (puzzle, brain teaser, tricky, riddle, prank, escape) aramanın dilidir ve ad/alt başlık/anahtar kelimelere dağıtıldı; ama sayfa rakiplerin "IQ testi" tonuyla değil, **sahneyle** açılıyor, çünkü bizi ayıran şey konu ve görünüm.

## 5. Oyunu ayıran 5 özellik (mesaj sırası)

1. **Şakayı yapan değil, bozan taraftasın.** Prank oyunlarının tersi: plan çocukta, hamle sende. Her ebeveynin tanıdığı anlar (priz, ruj, un, kedi).
2. **3B oda + gerçek fizik + ev kamerası.** Seçenek kartı yok; it, diz, kes, bantla, pompala. Robot süpürgeyi sür, kaydı geri sar, aynayla ışık yansıt.
3. **Yanlış hamle ceza değil, gösteri.** Ağır çekim komik kaza, anne yakalar, fotoğraf albüme düşer, polaroid kartla paylaşılır. Can yok, bekleme yok.
4. **Sürekli yeni fikir.** 3 dünya, 120 seviye; Ters Gün, Delilleri Karart, gece/elektrik kesintisi, final ve bonus seviyeleri; zincirleme planlar ve gizli çözümler.
5. **Evim.** Yıldızla döşenen 6 oda, duvar kâğıtları, serbest yerleştirme; çocuk yeni eşyaya koşar.

Destek mesajları: tek el, dikey, internetsiz bulmaca, 11 dil, günlük hediye, haftalık sıralama.

## 6. Dile göre ad eki ve arama mantığı (karar: `ad_arastirma.md` B önerisi)

| Dil | Ad | Alt başlık | Neden |
|---|---|---|---|
| tr | Mischief at Home: Zeka Oyunu | Komik bulmaca: yaramazı durdur | "zeka oyunu" ve "bulmaca" en çok tamamlanan kökler; şapkasız yazım |
| en | Mischief at Home: Brain Puzzle | Funny & tricky: stop the kid! | "brain puzzle" erişilebilir rekabet; "cozy" gizli alanda |
| en-GB | Mischief at Home: Brain Puzzle | Tricky teasers & funny riddles | ikinci İngilizce anahtar sözcük alanı (TR, DE, FR, MX, BR, ID, RU, KR vitrinlerinde de indekslenebilir) |
| de | Mischief at Home: Denkspiel | Knifflige Rätsel, Logik & Spaß | "Denkspiele" en zengin kök; "Rätsel" ayrı sözcük olarak alt başlıkta |
| fr | Mischief at Home: Casse-tête | Énigmes et jeu de réflexion | ek aynı kaldı |
| es | Mischief at Home: Acertijos | Juego de ingenio y lógica | "travesuras" aranmıyor; es-MX ABD'de de indekslenir |
| pt-BR | Mischief at Home: Enigmas | Jogo de lógica e raciocínio | "travessuras" yetişkin çağrışımlı |
| id | Mischief at Home: Asah Otak | Teka-teki lucu, game offline | "asah otak" ve "offline" en güçlü kökler |
| ru | Mischief at Home: Головоломка | Загадки на логику и квесты | ek aynı kaldı |
| ja | Mischief at Home: いたずら謎解き | ひらめき脳トレパズル | "謎解き" en büyük kök |
| ko | Mischief at Home: 두뇌 퍼즐 | 방탈출 넌센스 두뇌 게임 | "장난" oyuncak ve şaka uygulaması niyeti taşıyor |
| zh-Hans | Mischief at Home: 烧脑解谜 | 脑洞大开的趣味小游戏 | "熊孩子" yalnız okul öncesi uygulamaları getiriyor |

Marka her dilde Latin harfleriyle **Mischief at Home** olarak başta durur; ek ifade iki noktadan sonra gelir. Play başlığı App Store adıyla aynıdır. Açıklama gövdeleri çeviri değil uyarlamadır: hitap (tu, ты, você, 해요), oyundaki özel adlar ve o dilin tür sözcükleri kullanıldı.

## 7. Yazım kuralları (pakette uyulanlar)

- Ad ≤30, alt başlık ≤30, promosyon ≤170, anahtar kelimeler ≤100, açıklamalar ≤4000, Play kısa ≤80: hepsi python ile ölçüldü (`kontrol_raporu.txt`, sorun 0).
- Anahtar kelimeler: virgülden sonra boşluk yok; addaki ve alt başlıktaki sözcükler yinelenmedi; rakip adı yok; çocuk, bebek, anne, baba ve karşılıkları yok.
- Google Play: emoji yok, tamamı büyük harfli sözcük yok, yinelenen noktalama yok, sıralama/fiyat/promosyon sözü yok, "indir" çağrısı yok.
- Oyundaki özel adlar tablodaki çeviriyle aynı: Evim/My Home, Yaramazlık Albümü/Mischief Album, Ters Gün/Opposite Day, Günlük Hediye, Haftalık Sıralama.
- Yayından önce doğrulanacak iddialar: **120 seviye / 3 dünya** (yayın sürümünde açık mı), **bulmacalar internetsiz**, **11 dil**, **haftalık sıralama**, **can yok**.

## 8. Araştırma kaynakları

- Apple App Review Guidelines 1.3, 2.3.7, 2.3.8, 5.1.4: https://developer.apple.com/app-store/review/guidelines/
- Google Play metadata politikası: https://support.google.com/googleplay/android-developer/answer/9898842
- Google Play mağaza girişi en iyi uygulamalar: https://support.google.com/googleplay/android-developer/answer/13393723
- Apple ekran görüntüsü ölçüleri: https://developer.apple.com/help/app-store-connect/reference/screenshot-specifications
- Brain Test: Tricky Puzzles: https://apps.apple.com/us/app/id1486214495
- Prank Master 3D: https://apps.apple.com/us/app/id1528127833
- Tricky Prank: Annoying Quest: https://apps.apple.com/us/app/id6746737173
- Parenting Choices: https://apps.apple.com/us/app/id1523366362
- Save The Girl!: https://apps.apple.com/us/app/-/id1490384223
- Save the Boy: Rescue Puzzle: https://apps.apple.com/us/app/id6478595590
- Save the baby - Adventure game: https://apps.apple.com/app/id1495926853
- Prank Puzzle Tricky Party: https://apps.apple.com/app/id6744530337
- Trick Your Brain: Puzzle Fun: https://apps.apple.com/app/id6747886176

Sınır: Google Play sayfaları araçla okunamadı (Brain Test 2 Play sayfası boş döndü); Play kalıpları arama özetlerinden ve Google'ın kendi kural sayfalarından alındı. "Save the baby" sayfası doğrudan açılamadı (404), bilgisi arama özetinden.
