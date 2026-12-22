# Mischief at Home — Mağaza paketi özeti (2026-12-22, kullanıcı kararları işlendi)

Hiçbir mağaza paneline girilmedi, hiçbir şey yayınlanmadı, projede hiçbir dosya ve CSV değiştirilmedi, commit yok. Bütün çıktılar bu klasörde.

## Dosyalar

| Dosya | İçerik |
|---|---|
| `konumlandirma.md` | hedef kitle, rakip kalıpları, 5 ayırıcı özellik, kategori kararı, dile göre ad eki ve arama mantığı, kaynaklar |
| `ad_arastirma.md` | ad ve alt başlık araştırması (başka ajan; kararların dayanağı) |
| `appstore_<dil>.md` (12) | ad, alt başlık, promosyon, anahtar kelimeler, açıklama, Yenilikler; 11 dil + `en-GB` |
| `play_<dil>.md` (11) | başlık, kısa açıklama, tam açıklama, sürüm notu |
| `ekran_goruntusu_plani.md` | 8 kare, kamera, düzen, boyutlar, 11 dilde üst yazı |
| `video_senaryo.md` | 26 sn App Preview, sahne sahne |
| `simge_onerileri.md` | mevcut simgenin (kurabiye kavanozu) mağaza notları |
| `kontrol_raporu.txt` | python denetimi: her alanın sayısı, sınırı, politika taraması |
| `_arac/` | üretici: `uret.py`, `veri_a.py`, `veri_b.py`, `veri_karar.py` (kararlar), şablonlar. Metin değişirse `python -I _arac/uret.py` yeniden üretir ve ölçer |

## İşlenen kararlar

1. **Ad ve alt başlık:** `ad_arastirma.md` B önerisi. Play başlığı her dilde App Store adıyla aynı.

| Dil | Ad | Alt başlık |
|---|---|---|
| tr | Mischief at Home: Zeka Oyunu | Komik bulmaca: yaramazı durdur |
| en | Mischief at Home: Brain Puzzle | Funny & tricky: stop the kid! |
| en-GB | Mischief at Home: Brain Puzzle | Tricky teasers & funny riddles |
| de | Mischief at Home: Denkspiel | Knifflige Rätsel, Logik & Spaß |
| fr | Mischief at Home: Casse-tête | Énigmes et jeu de réflexion |
| es | Mischief at Home: Acertijos | Juego de ingenio y lógica |
| pt-BR | Mischief at Home: Enigmas | Jogo de lógica e raciocínio |
| id | Mischief at Home: Asah Otak | Teka-teki lucu, game offline |
| ru | Mischief at Home: Головоломка | Загадки на логику и квесты |
| ja | Mischief at Home: いたずら謎解き | ひらめき脳トレパズル |
| ko | Mischief at Home: 두뇌 퍼즐 | 방탈출 넌센스 두뇌 게임 |
| zh-Hans | Mischief at Home: 烧脑解谜 | 脑洞大开的趣味小游戏 |

   - Anahtar sözcükler en ve tr'de rapordakiyle birebir; öbür dillerde raporun §7 listesinden kuruldu, kalan yer aynı niyetteki sözcüklerle dolduruldu.
   - Anahtar sözcüklerden çocuk/bebek/anne/baba ve bütün dillerdeki karşılıkları çıkarıldı; betik bunu artık otomatik denetliyor. Play kısa açıklamalarında da çocuk sözcüğü yok (es, pt-BR, id yeniden yazıldı).
   - Türkçe metinlerde "zekâ" yerine "zeka" (arama yazımı).
2. **Kategori:** genel, Bulmaca. Reklam ve satın alma bildirimi satırı her açıklamanın sonunda (artık isteğe bağlı değil). Karma kitle, yaş ekranı, ABD ilk sürümde açık, anket "seyrek ve hafif çizgi şiddet": `konumlandirma.md` §3.
3. **Simge:** mevcut simge (`Assets/_Oyun/Arayuz/Ikon/Ikon_1024.png`); yeni öneri yok.
4. **İlk ekran görüntüsü:** yanlış/doğru bölünmüş kare (K1).
5. **en-GB:** `appstore_en-GB.md` eklendi (ikinci İngilizce anahtar sözcük alanı; açıklama en-US'un Birleşik Krallık yazımlı kopyası). Rapordaki listeden "mom" çıkarıldı, yerine "cosy" kondu.

## Denetim sonucu

Sorun sayısı: **0**. Bütün alanlar sınırın altında; emoji, tamamı büyük harf sözcük, yinelenen noktalama, "ücretsiz/free", sıralama iddiası, "indir" çağrısı ve "çocuklar için" ifadesi yok; anahtar kelimelerde ad/alt başlık sözcükleri ve çocuk/ebeveyn sözcükleri yok. (Açıklama sütunları bildirim satırı dahil ölçüldü. en-GB için Play dosyası yok; o satırın Play sütunları yalnız bilgi.)

| Dil | Ad (30) | Alt başlık (30) | Promosyon (170) | Anahtar (100) | Açıklama (4000) | Yenilikler | Play başlık (30) | Play kısa (80) | Play tam (4000) |
|---|---|---|---|---|---|---|---|---|---|
| tr | 28 | 30 | 136 | 97 | 2077 | 136 | 28 | 73 | 2244 |
| en | 30 | 29 | 152 | 97 | 2190 | 145 | 30 | 75 | 2389 |
| en-GB | 30 | 30 | 152 | 100 | 2191 | 145 | 30 | 75 | 2390 |
| de | 27 | 30 | 139 | 96 | 2485 | 150 | 27 | 76 | 2651 |
| fr | 28 | 27 | 141 | 97 | 2468 | 157 | 28 | 73 | 2635 |
| es | 27 | 25 | 151 | 95 | 2379 | 163 | 27 | 77 | 2563 |
| pt-BR | 25 | 27 | 151 | 99 | 2284 | 153 | 25 | 77 | 2457 |
| id | 27 | 28 | 162 | 100 | 2365 | 148 | 27 | 75 | 2534 |
| ru | 29 | 26 | 147 | 98 | 2149 | 146 | 29 | 74 | 2310 |
| ja | 25 | 10 | 72 | 92 | 1020 | 79 | 25 | 45 | 1108 |
| ko | 23 | 13 | 80 | 87 | 1149 | 79 | 23 | 45 | 1239 |
| zh-Hans | 22 | 10 | 51 | 82 | 786 | 58 | 22 | 30 | 853 |

## Açık kalanlar

1. **Sayı iddiaları:** metinler "3 dünya, 120 seviye, 6 oda, 11 dil, internetsiz bulmaca, can yok, haftalık sıralama" diyor; tasarım belgelerinden alındı, yayın sürümüyle karşılaştırılmadı.
2. **Son okuma:** ja, ko, zh-Hans, id, ru (en azından ad, alt başlık, ilk paragraf) ana dili konuşan birine okutulmalı.
3. **Video:** 26 sn tam sürüm mü 15 sn kısa sürüm mü; ilk yüklemede yalnız en + tr mi.
4. **Eski paket:** `Tasarim/Magaza/` (2026-12-14, "40 seviye / 5 bölüm", eski simge) bu paketle değiştirilecek; taşımayı koordinatör yapacak.
5. `ad_arastirma.md` §9'daki doğrulamalar (ticari marka taraması, gerçek arama hacmi, en-GB indeksleme listesi, Türkçe ek/şapka eşlemesi) duruyor.

## Bilinen sınırlar

- Google Play sayfaları bu çalışmada araçla okunamadı; Play kalıpları arama özetlerine, Google'ın kural sayfalarına ve `ad_arastirma.md`'deki otomatik tamamlama ölçümlerine dayanıyor.
- Apple'ın zorunlu ekran görüntüsü boyutu yükleme anında App Store Connect'te doğrulanmalı.
- Seviye numaraları planda yok; kareler görev anahtarıyla tanımlandı.
