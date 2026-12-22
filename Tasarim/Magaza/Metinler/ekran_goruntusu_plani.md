# Mischief at Home — Ekran görüntüsü planı (2026-12-22)

Yalnız plan; çekim Unity'den sonra yapılacak. Eski plan `Tasarim/Magaza/ekran_goruntusu_plani.md` (v2, 2026-12-14) 40 seviyelik eski düzene göreydi; rakip görsel araştırması (§1) hâlâ geçerli, kare listesi bu belgeyle yenilenir.

## 1. Boyutlar

| Mağaza / cihaz | Boyut (dikey, piksel) | Adet | Not |
|---|---|---|---|
| iPhone 6,9" | **1320 × 2868** (kabul edilen öbürleri: 1290 × 2796, 1260 × 2736) | 8 (en çok 10) | Ana set. Yüklenirse 6,5" için ayrı set şart değil |
| iPhone 6,5" | **1284 × 2778** ya da 1242 × 2688 | 8 | 6,9" setinden küçültülüp kenarı kırpılarak üretilir (oran neredeyse aynı) |
| iPad 13" | 2064 × 2752 | 0 | **Gerekmiyor:** proje `targetDevice: 0` (yalnız iPhone). iPad desteği açılırsa ayrı çekim gerekir |
| Android telefon | **1080 × 1920** (9:16; daha keskin için 1440 × 2560) | 8 (en çok 8) | Oran iPhone'dan farklı; ayrı çekim ya da güvenli alanlı kırpma. Öneri listesine girmek için en az 3 adet 9:16, kısa kenar ≥1080 |
| Play öne çıkan görsel | 1024 × 500 | 1 | Yazı ortada, kenarlarda %15 boş pay; fiyat ve sıralama sözü yok |
| App Preview (video) | 886 × 1920 | 1–3 | Bkz. `video_senaryo.md` |

Biçim: PNG ya da JPEG, saydamlık yok. Yükleme anında App Store Connect'in istediği zorunlu boyut ekranda doğrulanır (Apple bu tabloyu yılda bir değiştiriyor).

Çekim önerisi: Unity Game penceresinde iki çözünürlük tanımlanır (1320 × 2868 ve 1080 × 1920); her kare iki oranla alınır. Önemli içerik dikeyde orta %70'te tutulur ki kırpma hiçbir şeyi kesmesin.

## 2. Kare düzeni (hepsinde ortak)

```
+---------------------------+
|  keçe yama başlık bandı   |  üst %16–18 (Google: yazı görselin en çok %20'si)
|  (1–2 satır, ≤32 karakter)|  dikişli keçe yama, logo ile aynı kiremit/hardal tonları
+---------------------------+
|                           |
|   tam ekran oyun görüntüsü|  cihaz çerçevesi yok, kenardan kenara
|   (gerçek arayüzle)       |  ilk 3 karede gerçek oyun arayüzü görünür (Google kuralı)
|                           |
|                           |
|   [küçük logo, sol alt]   |  yalnız 1. ve 8. karede
+---------------------------+
```

- Yazı tipi: oyundaki gömülü font; CJK dillerde oyundaki Noto.
- Bindirme yalnız oyunda zaten olan öğelerden: parlayan yardımcı el, ipucunun noktalı yolu, keçe ✗/✓ damgası, "YAKALANDI!" mührü.
- Hiçbir karede: fiyat, ipucu dükkânı, teklif rozeti, reklam düğmesi, "indir" çağrısı, sıralama iddiası, telefon çerçevesi, gerçek insan eli.
- Arka plan rengi kareler arasında akar (K1–K3 kiremit, K4–K6 çamgöbeği, K7–K8 hardal), ama her kare tek başına okunur; panorama yok.
- İlk 3 kare kancadır (aramada yalnız bunlar görünür): ne oyunu, imza mekaniği, mizah.

## 3. Kareler (8)

Seviye numaraları çekim sırasında haritadan doğrulanır; aşağıda görev anahtarı (`Arayuz.csv`) ve görev cümlesi verildi.

| # | An | Seviye (anahtar) | Kamera | Ne görünür | Bindirme | Mesaj |
|---|---|---|---|---|---|---|
| K1 | **Yanlış / doğru bölünmüş kare** | Vazo (`oyun.gorev.vazo`: "Çocuk vazoya gözünü dikti!") | Ev kamerası, Salon · KAM 1 (tavan köşesi) | Üst yarı: vazo kanepede, çocuk zıplıyor, vazo havada. Alt yarı: vazo rafta, çocuk aşağıda "?" balonuyla | Üstte keçe ✗, altta ✓; alt yarıda parlayan el + vazodan rafa noktalı yol; sol altta küçük logo | Oyunun ne olduğu tek bakışta |
| K2 | **Ağır çekim** | Priz (`oyun.gorev.priz`: "Elinde çatal, gözü prizde!") | Ev kamerası, Salon · KAM 1; ağır çekim vinyeti açık | Çatallı çocuk prize uzanmış, balonda priz resmi; yardımcı el priz kapağını götürüyor | Kapaktan prize noktalı yol | İmza mekaniği ve gerilim |
| K3 | **Komik kaza + anne yakalar** | Un (`oyun.gorev.un` ya da `yn06.gorev`: "Yerde un yığınları…") | Sinematik omuz çekimi (anne önde kenarda, çocuk karşıda) | Un bulutu en büyük anında, bembeyaz çocuk masum yüzle, anne parmakla gösteriyor | Köşede "YAKALANDI!" mührü (oyundaki) | Yanlış hamle bir gösteri; mizah |
| K4 | **Delilleri karart** | `yn15.gorev`: "Kavanoz çoktan kırıldı ve anne geliyor!" | Ev kamerası, Mutfak; ekranın alt yarısında keçe joystick | Robot süpürge kırıntıları topluyor, anne süre çubuğu dolmak üzere, çocuğun ağzı reçel | Yok (arayüz yeterli) | Farklı seviye türü, araç sürme |
| K5 | **Kaydı geri sar** | `d3_98.gorev`: "…kedi kapının anahtarını 4 saniye önce bir yere düşürdü!" | Ev kamerası (yazlık antre) + kayıt geri sarma çubuğu ekranda | Görüntüde geri sarma çizgileri, kedi ağzında anahtarla yarı saydam "hayalet" iz, çocuk kapıya gidiyor | Geri sarma düğmesinde parlayan el | Kaçış odası tadında keşif; "bunu başka oyunda görmedim" |
| K6 | **Yeni dünya** | Dünya 3 "Kumsal Firarı", `d3_112.gorev` (yazlık panayırı: süs feneri, limonata kulesi) ya da `d3_94.gorev` (kum kalesi, Ters Gün) | Ev kamerası (güneşli avlu); sağ üstte küçük dünya flaması | Güneşli avlu, fenerler, limonata kulesi, büyükanne arka planda | Yok | İçerik bolluğu: 3 dünya, 120 seviye |
| K7 | **Evim** | Evim › Düzenle (Salon ya da Çocuk odası, yarı döşeli) | Evim oda kamerası, çekmece açık | El koltuğu sürüklüyor, yeşil iz plakası, altta eşya çekmecesi, çocuk yeni oyuncağa koşuyor | Parlayan el | Meta ev, cozy kitle |
| K8 | **Albüm ve polaroid** | Yaramazlık Albümü ya da paylaşım kartı | Arayüz ekranı (albüm ızgarası), önde bir polaroid kart hafif eğik | 6–8 kaza fotoğrafı (un, köpük, çamur, kedi), öndeki kartta "YAKALANDI!" | Yok; sol altta küçük logo | Koleksiyon ve paylaşım; kapanış |

Yedek kareler (A/B için): "Yer lav oldu!" (`sv33.gorev`, çocuk odası), keçe yakın plan pop-up (makas ya da kadran), gece/el feneri seviyesi (`d2_74.gorev`, karanlık balkon, ışıklı balon), Ters Gün (`sv14.gorev`, anneye kek).

**Karar (2026-12-22):** ilk kare K1, yanlış/doğru bölünmüş kare. Yayından sonra Play mağaza deneyinde K1↔K3 sınanabilir.

## 4. Üst yazılar (11 dil, hepsi ≤32 karakter, python ile ölçüldü)

| Dil | K1 | K2 | K3 | K4 | K5 | K6 | K7 | K8 |
|---|---|---|---|---|---|---|---|---|
| tr | Minik yaramazı atlat! | Ağır çekim: çabuk düşün! | Yanlış hamle? Puf! | Anne gelmeden delilleri karart | Kaydı geri sar, anahtarı bul | 3 dünya, 120 zeka bulmacası | Evini dilediğin gibi döşe | Her kaza albüme! |
| en | Outsmart the little rascal! | Slow-mo. Think fast! | Wrong move? Poof! | Tricky one: hide the evidence | Rewind the tape, find the key | 3 worlds, 120 brain puzzles | Furnish your cozy home | Every oops goes in the album |
| de | Überliste den Wirbelwind! | Zeitlupe: schnell denken! | Falscher Zug? Puff! | Beweise weg, bevor Mama kommt | Spul zurück, finde den Schlüssel | 3 Welten, 120 Level | Richte dein Zuhause ein | Jedes Missgeschick ins Album |
| fr | Déjoue le petit filou ! | Ralenti : réfléchis vite ! | Mauvais geste ? Pouf ! | Cache les preuves à temps | Rembobine, trouve la clé | 3 mondes, 120 niveaux | Meuble ta maison cosy | Chaque gaffe dans l'album |
| es | ¡Adelántate al peque! | Cámara lenta: ¡piensa rápido! | ¿Te equivocaste? ¡Puf! | Esconde las pruebas a tiempo | Rebobina y encuentra la llave | 3 mundos, 120 niveles | Amuebla tu casa a tu gusto | Cada desastre, al álbum |
| pt-BR | Engane o pequeno levado! | Câmera lenta: pense rápido! | Errou? Puf! | Esconda as provas a tempo | Rebobine e ache a chave | 3 mundos, 120 fases | Mobilie a casa do seu jeito | Cada desastre vai pro álbum |
| id | Akali si kecil yang usil! | Gerak lambat: pikir cepat! | Salah langkah? Puf! | Sembunyikan bukti tepat waktu | Putar mundur, temukan kunci | 3 dunia, 120 level | Tata rumah sesukamu | Tiap kekacauan masuk album |
| ru | Перехитри озорника! | Замедление: думай быстро! | Ошибся? Пуф! | Спрячь улики до прихода мамы | Отмотай запись, найди ключ | 3 мира, 120 уровней | Обставь свой уютный дом | Каждая авария идёт в альбом |
| ja | いたずらっ子の先を読め！ | スローモーション中に考えよう | まちがえたら…ボフッ！ | ママが来る前に証拠をかくせ | 録画を巻き戻してカギをさがそう | 3つのワールド、120レベル | マイホームを自由に模様替え | 失敗はぜんぶアルバムに |
| ko | 꼬마 말썽쟁이보다 한발 먼저! | 슬로 모션: 빨리 생각하세요! | 잘못 움직이면? 펑! | 엄마가 오기 전에 증거를 숨겨라 | 녹화를 되감아 열쇠를 찾아라 | 3개 월드, 120개 레벨 | 내 집을 마음대로 꾸미기 | 모든 사고는 앨범 속으로 |
| zh-Hans | 抢在小淘气前面！ | 慢动作：快想办法！ | 走错一步？噗！ | 妈妈进门前隐藏证据 | 倒回录像，找到钥匙 | 3 个世界，120 关 | 随心布置温馨的家 | 每次翻车都进相册 |

Arama notu (`ad_arastirma.md` §8): Apple üst yazı metnini de indeksliyor olabilir; bu yüzden en ve tr K6 yazısında "brain puzzle" / "zeka bulmacası", en K4'te "tricky", en K7'de "cozy home" doğal biçimde geçiyor.

Yazım: tümce düzeni (yalnız ilk harf büyük), en çok bir ünlem; tamamı büyük harf kullanılmaz (Play kuralı ve taşma riski). "3 dünya, 120…" karesi yayındaki seviye sayısıyla eşleşmeli.

## 5. Çekim kontrol listesi

- Dil her set için oyunun dil ayarından değiştirilir; arayüzdeki yazılar da o dilde olmalı (karışık dil ret sebebi olabilir).
- Test düğmeleri (sıfırla, FPS göstergesi) kapalı; hata ayıklama yazısı yok.
- Hiçbir yazı panel dışına taşmıyor (özellikle de, ru, fr).
- Saat/pil çubuğu yok (Unity çekimi zaten temiz).
- Apple 2.3.3: kareler uygulamayı kullanım hâlinde gösterir; yalnız başlık sanatından oluşan kare yok.
