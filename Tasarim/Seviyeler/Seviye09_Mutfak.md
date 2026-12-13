# Seviye 9 — Kurabiye operasyonu (Mutfak, zincirleme 3 adım)

**Tür:** Zincirleme (`BolumTuru.Zincirleme`) · **Zorluk:** zor · **Kod:** `SahneKurucu.Mutfak.cs → Seviye09()`
**Güdü:** açlık/tatlı. **Öğrettiği:** zincir + dal (bir hamle zinciri kısaltır), mıknatıslı çocuk kilidi (anahtar → kilit, yeni anahtar türü), kaynağı kapatma (ters köşe).

## Hikâye ve akış
Anne kurabiye kavanozunu masada unutmuş. Çocuğun üç adımlı planı var; her adım bozulunca bir sonrakine geçer. Her adımda çocuk hedefe yaklaşınca 20 sn ağır çekim.

| # | Durum | Hedef | Doğru hamle | Sonraki |
|---|---|---|---|---|
| 1 | `kavanoz` | kavanoz (masa) | kavanozu yükseğe kaldır: buzdolabı üstü, açık raf, baharat rafı | `tabure` |
| 1′ | (dal) | | kavanozu kapaklı dolaba koy, kapağı kapat (çocuk kilidi: tırmanmak işe yaramaz) | `ocak` (2. adım atlanır) |
| 2 | `tabure` | basamak taburesi | tabureyi de yükseğe ya da kilitli dolaba kaldır | `ocak` |
| 3 | `ocak` | ocak düğmeleri ("Fırında kendi kurabiyemi yaparım!") | **düğme kapağını** düğmelerin önüne tak | başarı |

Yetişirse kazalar: 1 → `kavanozKapti`, 2 → `tirmandi` (kavanoz nerede olursa çocuk oraya tırmanır), 3 → `ocak`.

## Keşif / bulmaca (3. adımın anahtarı)
- Düğme kapağı, çekmeceli tezgâhın **mıknatıs kilitli** üst çekmecesinde (gerçek ürün: dışarıdan görünmeyen mıknatıslı çocuk kilidi; kilit plakasının yanında kırmızı mıknatıs etiketi).
- **Mıknatıs anahtar** buzdolabının kapağında, süs mıknatısların ve çocuğun resminin arasında, yetişkin boyunda (1,3 m). Mantık: evlerde bu anahtar gerçekten buzdolabına yapıştırılır.
- Anahtarı kilide sürükle → kilit açılır, çekmece kendiliğinden açılır, kapak havada süzülür → ocağın düğmelerine bırak.
- Orta çekmece tahta kaşık, alt çekmece boş. **Ekmek kutusu** (arka tezgâh) dokununca açılır: içinde kurabiye adam (gizli çözüm).
- Oyuncu kilidi 1. ya da 2. adımda önceden açıp kapağı erkenden takabilir; çocuk 3. adıma gelince hazır kapak görüp hemen vazgeçer (önceden hazırlık ödüllenir).

## Çözümler
- **Doğru zincir:** kavanoz → buzdolabı üstü; tabure → buzdolabı üstü (öbür yer) / raf / kilitli dolap; anahtar → kilit, kapak → ocak düğmeleri.
- **Dal (zinciri kısaltan):** kavanoz kilitli dolapta → 2. adım atlanır.
- **Ters köşe (3. adım, gizli):** duvardaki doğalgaz **vanasına** dokun (kol dik döner, gaz kapanır) → düğme dönse de ocak yanmaz.
- **Gizli (her adımda, güdü tatmini):** ekmek kutusundaki **kurabiye adamı** çocuğa ver / önüne koy → çocuk gidip alır, kameraya dönüp kıkırdar. Kural tutarlı: bütün kavanoz verilirse kaza, tek kurabiye verilirse plan biter.
- **Mantıklı ama yanlış (komik kaza):**
  - Kavanoz tezgâha / dolap üstüne / masaya / yere / ocağa → "Kavanoz tam boyunda: kucakladı, sevinçten zıpladı, çat!" (1. adımda düzeltilebilir; 2–3. adımda **hemen**).
  - Kavanozu çocuğa vermek → "Bütün kavanozu ona verdin: kurabiye bayramı! Çat!"
  - Tabure tezgâha / dolap üstüne / masaya / ocağa → "Tabure hâlâ boyunda: hop hop yukarı, kavanoz aşağı, çat!" (3. adımda geri indirmek de **hemen**).
  - Tabureyi çocuğa vermek → "Taburesini eline verdin: dayadı, tırmandı, çat!"
  - 3. adımda tencereyi ocağın üstüne koymak → "Tencere ocakta, aşçı hazır: \"Kurabiye pişiriyorum!\" Tık tık tık, anne koşarak geldi!"
  - Düğme kapağını çocuğa vermek → "Kapağı oyuncak sandı, fırlattı, düğmeye uzandı: tık tık tık!"
  - Kavanozu sert düşürmek → `kirildi`.
- Ocak kazası güvenli ve komiktir: ateş yok; çakmak tıkırdar, anne koşar gelir.

## Eşya × yer tablosu
| Eşya \ Yer | buzdolabı üstü | açık raf | yuksek | dolap içi + kapak | dolap üstü / tezgâh / alcak / ocak üstü / yer | çocuğa ver |
|---|---|---|---|---|---|---|
| kavanoz (1) | → tabure | → tabure | → tabure | → ocak (dal) | ✘ kavanozAlcak | ✘ hemen |
| kavanoz (2, 3) | etkisiz | etkisiz | etkisiz | (2) → ocak | ✘ hemen | ✘ hemen |
| tabure (1) | hazırlık (2'ye girerken hemen sayılır*) | hazırlık* | — | — | etkisiz | etkisiz |
| tabure (2) | → ocak | → ocak | → ocak | → ocak | ✘ tabureAlcak (yer: çocuk peşinden döner) | ✘ hemen |
| tabure (3) | — | — | — | — | ✘ hemen | ✘ hemen |
| düğme kapağı | | | | | ocak düğmeleri: ✔ (3) / hazırlık (1, 2) | ✘ hemen (3) |
| tencere (3) | | | | | ocak üstü: ✘ tencere | |
| kurabiye adam | | | | | ★ gizli (yer, alçak, tezgâh, dolap üstü) | ★ gizli |
| vana (dokun) | ★ ters köşe (3) |

\* Nokta yuvalarda (buzdolabı üstü, açık raf) önceden konan tabure 2. adıma girerken hazır sayılır (`HazirGecis`).

## Yerleşim (metre; oda 4,5 × 4,5; kamera (-2,05; 2,5; -2,05))
Ortak mobilya Seviye 5 ile aynı (buzdolabı, ocak, kapaklı dolap + 1,55 m raf, masa + 2 sandalye, sabit lavabolu arka tezgâh, baharat rafı). Farklar:
| Nesne | Konum | Açı | Not |
|---|---|---|---|
| Çekmeceli tezgâh `Mobilya/MtfTezgahKilitli` | (1,95; 0; 0,75) | 90 | üst çekmece mıknatıs kilitli (`miknatisKilit`) |
| Kavanoz `Esya/MtfKavanoz` | (-0,75; 0,725; -0,45) | 0 | masada |
| Tabure `Esya/MtfTabure` | (0,45; 0; 1,45) | 15 | dolap ile lavabo arası |
| Mıknatıs anahtar `Esya/MtfMiknatis` | (-1,99; 1,30; 1,568) | 0 | buzdolabı kapağında, yerinde sabit |
| Düğme kapağı `Esya/MtfDugmeKapagi` | üst çekmece | 0 | |
| Tahta kaşık | orta çekmece | 90 | |
| Ekmek kutusu `Esya/MtfEkmekKutusu` + kurabiye `Esya/MtfKurabiye` | (0,98; 0,90; 1,98) | 0 | kurabiye kilitli (kutu açılınca süzülür) |
| Vana `Esya/MtfVana` | (-0,62; 1,35; 2,25) | 0 | ocak ile dolap arası duvarda |
| Fizik oyuncakları | tencere (1,95; 0,9; 1,95), elma (masa), yeşil küp (0,2; 0,09; -0,9) | | |
| Çocuk | (0,80; 0; -1,50) | 124 | |

## İpucu
1. adım: kavanoz → `buzdolabi1`. 2. adım: tabure → `buzdolabi2`. 3. adım: mıknatıs anahtar → mıknatıs kilidi.

## Yeni mekanik
Yeni çalışma-zamanı kodu yok. Mevcut `Kilit` bileşeni başka bir anahtar kimliğiyle (`miknatis`) kullanılır; anahtar `yerindeSabit` ile buzdolabı kapağına "yapışık" durur. Zincirin dalı (`kavanoz → dolapKapali → ocak`) mevcut geçiş ağıyla yazıldı.
