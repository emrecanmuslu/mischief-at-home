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

{{OZET_TABLO}}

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
