# Mischief at Home — Oyun Tasarım Belgesi (GDD)

> Çalışma adı. Bu belge, tasarım kararlarının tek kaynağıdır. Yeni karar alınınca burası güncellenir.
> **Durum:** 2026-12-13, sıfırdan yeniden yazıldı (kullanıcıyla soru-cevap). Hedef: 10 bölümlük deneme sürümü.

---

## 1. Tek cümle

Çocuk bir yaramazlığa hazırlanır. Oyuncu, odaya yukarıdan bakan **görünmez bir el** olarak eşyaları dokunup sürükler ve felaketi önler. Yanlış hamle komik bir kazaya döner.

## 2. Temel kararlar

| Konu | Karar |
|---|---|
| Platform | Android ve iOS. Deneme önce **yalnız bilgisayarda**, Unity'de dikey pencerede oynanır. |
| Ekran | Dikey, tek elle oynanır. |
| Tür | Bölüm bazlı, casual bulmaca. |
| Çekirdek | **Yaramazlığı engelle.** |
| Oyuncu | Görünmez el. Ebeveyn ya ekranda yoktur ya da arka planda meşguldür (telefonda, yemek yapıyor, uyuyor). |
| Zaman | **Karışık:** çoğu bölüm sıralıdır, çocuk ancak oyuncu bir şey yapınca ilerler. Bazı "acil" bölümler zamanlıdır. |
| Yanlış hamle | Komik kaza ve **can sistemi** (bölüm 7). |
| Hedef kitle | Geniş kitle, **13+**. Tema çocuk ama oyun "çocuklar için" pazarlanmaz. |
| Görsel | Stilize, sevimli aile; sade low-poly oda ve eşyalar; pastel ortam; etkileşimli eşyalar daha canlı renkte; izometrik kamera. |
| Varlıklar | Ücretsiz paketler (CC0/CC-BY, ticari kullanıma açık: Quaternius, Kenney, Poly Pizza…) ve Blender. Animasyonlar Mixamo. |
| Dil | Altyapı baştan çok dilli. Geliştirme **Türkçe** ilerler; öbür diller sonra Türkçe üzerinden eklenir. |
| İlk hedef | **10 bölümlük deneme sürümü.** Mağaza çıkışı değil, eğlenceli mi diye sınamak için. |

## 3. Oynanış döngüsü

1. **Bölüm açılır.** Kamera odayı gösterir. Çocuk yaramazlığın "niyetini" belli eder: bakar, işaret eder, kıkırdar. Ekranda kısa bir düşünce balonu çıkar (ör. vazonun resmi + yaramaz yüz). Yazı neredeyse yoktur.
2. **Oyuncu odayı inceler.** Etkileşimli eşyalar hafifçe parlar ya da canlı rengiyle ayrılır.
3. **Oyuncu hamle yapar.** Dokunur, sürükler, iki eşyayı birleştirir ya da envanterden kullanır.
4. **Çocuk tepki verir:**
   - **Doğru hamle:** çocuğun planı bozulur. Çocuk şaşırır, vazgeçer ya da başka bir şeye yönelir. Çok adımlı bölümde bir sonraki adıma geçilir.
   - **Yanlış hamle:** komik kaza olur (çocuk değil, durum komiktir; kimse zarar görmez), 1 can gider ve bölüm baştan başlar.
5. **Bölüm biter.** Kısa başarı anı (çocuk masum masum gülümser, ebeveyn hiçbir şeyden habersiz), ardından 1–3 yıldız.

### Bölüm türleri

- **Sıralı (çoğunluk):** çocuk adım adım ilerler, bir adıma ancak oyuncu hamle yapınca geçer. Düşünme süresi sınırsızdır.
- **Zamanlı ("acil", az sayıda):** çocuk hedefe gerçek zamanlı ve yavaşça ilerler. Ekranda süre çubuğu ya da çocuğun hedefe yaklaşması görünür. Gerilim ve komedi için kullanılır.

### Etkileşimler

| Etkileşim | Ne yapar | Örnek |
|---|---|---|
| Dokun | Aç/kapa, yak/söndür, çal | Televizyonu açıp dikkat dağıtmak |
| Sürükle | Eşyayı taşı | Vazoyu yüksek rafa koymak |
| Birleştir | İki eşyayı birleştir | Bant + priz kapağı |
| Envanter | Eşyayı al, sonra uygun yerde kullan | Kurabiyeyi alıp köpeğe vermek |

Her bölüm hepsini kullanmaz. Yeni etkileşim ilk çıktığı bölümde oynanarak öğretilir; uzun eğitim ekranı yoktur.

### Çocuk davranışı

Çözümü etkileyen davranışlar **deterministiktir**: her denemede aynı çalışır, oyuncu çözümü öğrenebilir. Yalnız süs hareketleri (kıpırdanma, kıkırdama) rastgeledir.

## 4. Mizah

- **Fiziksel:** abartılı ama zararsız kazalar (un patlaması, köpüklü banyo taşması, kedinin tüyleri diken diken).
- **Durumsal:** her ebeveynin tanıdığı anlar (duvara ruj, prize çatal, köpeğe ojeyle süs).
- **Tepki:** çocuğun masum yüzü, ebeveynin hiçbir şeyden haberi olmaması.
- **Sınır:** şiddet yok, çocuk asla gerçekten incinmez. Kaza komik ve sevimli kalır.

## 5. Karakterler

- **Çocuk (ana karakter):** 4–5 yaşında, meraklı, yaramaz ama sevimli. Yüz ifadesi okunaklı: niyet, şaşkınlık, kıkırdama, mızmızlanma.
- **Anne ve baba:** arka planda meşgul. Yalnız bazı bölümlerde görünür.
- **Evcil hayvan (kedi ya da köpek):** hem yaramazlığın kurbanı hem çözümün parçası olabilir.
- İsimler daha sonra belirlenecek. GDD'deki "oyuncu ismi değiştirebilir" fikri sonraya bırakıldı.

## 6. Deneme sürümü: 10 bölüm taslağı

Tek ev, tek aile. Kullanıcı seçip değiştirecek; çözümler deneme sırasında netleşir.

| # | Oda | Yaramazlık | Örnek çözüm | Tür | Öğrettiği |
|---|---|---|---|---|---|
| 1 | Salon | Çocuk sehpadaki vazoya uzanıyor | Vazoyu yüksek rafa sürükle | Sıralı | Sürükleme |
| 2 | Salon | Prize çatal sokmaya gidiyor | Priz kapağını prize tak | Sıralı | Dokunma + sürükleme |
| 3 | Çocuk odası | Kedinin kuyruğunu çekecek | Yün yumağını yuvarla, kedi kaçsın, çocuk yumağa koşsun | Sıralı | Dikkat dağıtma |
| 4 | Koridor | Annenin rujuyla duvara resim | Rujun yerine boya kalemi ve kâğıt koy | Sıralı | Değiştirme (envanter) |
| 5 | Mutfak | Un paketine tırmanıyor | Sandalyeyi çek, çocuk yetişemesin | Zamanlı | İlk zamanlı bölüm |
| 6 | Banyo | Babanın tıraş köpüğünü sıkacak | Köpüğü dolaba kaldır, yerine baloncuk şişesi ver | Sıralı | Birleştirme/değiştirme |
| 7 | Bahçe | Çamurdan halıya koşacak | Hortumu aç, çocuk su oyununa dalsın; paspası kapıya koy | Sıralı, 2 adım | Çok adımlı |
| 8 | Salon | Televizyon kumandasını akvaryuma atacak | Kumandayı al, televizyonu çizgi filme aç | Zamanlı | Dokunma + envanter |
| 9 | Çocuk odası | Kardeşin kulesini yıkacak | Yastıkları diz, sonra çocuğa kendi bloklarını ver | Sıralı, 3 adım | Bileşik |
| 10 | Bütün ev (final) | Gizlice kurabiye kavanozuna ulaşma planı | Üç odada sırayla planı boz | Karışık | Final |

Her bölümde en az bir **gizli etkileşim** ya da alternatif çözüm olabilir. Bunlar yıldız ve koleksiyon katkısı sağlar, zorunlu değildir.

## 7. Can sistemi

**Son ürün:**
- En çok 5 can. Yanlış hamle (komik kaza) 1 can götürür.
- Eksik can başına 30 dakikada +1 can. Can dolunca sayaç durur.
- Can bitince oyuncu bekler, ödüllü reklam izleyip +1 can alır ya da can paketi satın alır.
- Hile önlemi: yerel saat tek güven kaynağı olmaz. Sunucu zamanı ve doğrulama çıkışa doğru tasarlanır.

**Deneme sürümünde can sistemi kodda hazırdır ama kapalıdır** (ayarla açılır). Önce bölümlerin eğlencesi sınanır.

## 8. Yıldız, ipucu, ödül

- **Yıldız (1–3):**
  - Yanlış hamle yapmadan çözmek.
  - İpucu kullanmamak.
  - Gizli etkileşim ya da alternatif çözüm bulmak.
  - Yalnız zamanlı bölümlerde süre.
- **İpucu (kademeli):**
  1. Kısa yönlendirme, düşünce balonu.
  2. İlgili eşyayı parlatma.
  3. Çözümü gösterme.

  Oyuncu ipucu almadan da her bölümü çözebilir.
- **Koleksiyon:** aile fotoğrafları, oyuncaklar, dekorasyon. Bulmacayı kolaylaştırmaz.

## 9. Gelir (son ürün — deneme sürümünde yok)

- Ödüllü reklam (isteğe bağlı): can, ipucu.
- Geçiş reklamı: seyrek, bölüm çözüm anını asla bölmez.
- Uygulama içi satın alma:
  - Can paketi, ipucu paketi.
  - Reklamsız sürüm.
  - Sonra özel dünyalar.
- Ödeme ana ilerlemeyi kilitlemez.

## 10. Kayıt ve çevrimdışı

- **Deneme sürümü:** yerel kayıt (bölüm, yıldız, ayarlar).
- **Son ürün:**
  - Bulmacalar internetsiz oynanır.
  - Reklam ve mağaza internet ister.
  - Bulut kayıt ve hesap bağlama sonraya bırakıldı.

## 11. Dil

- Ekranda görünen bütün metinler dil tablosundan gelir; kod içine metin gömülmez.
- Geliştirme Türkçe ilerler; İngilizce ve öbür diller sonra eklenir.
- Oyunda yazı az tutulur, anlatım görseldir (düşünce balonu, ikon, yüz ifadesi).
- Arayüz uzun metne uyar, taşma olmaz.

## 12. Teknik

- **Motor:** Unity 6000.3.28f1, URP (mobil ve PC işleme ayarları), Input System. Hedef platform Android, deneme editörde dikey pencerede.
- **Tek oyun sahnesi + bölüm verisi:**
  - Her bölüm bir `ScriptableObject` (BolumTanimi). İçinde şunlar tanımlanır:
    - oda seti
    - karakterler
    - eşyalar ve başlangıç yerleri
    - çocuğun adımları (sıralı/zamanlı)
    - doğru ve yanlış hamleler
    - kaza sonuçları
    - ipucu adımları
    - yıldız ölçütleri
    - metin anahtarları
  - Bölümler için ayrı sahne kurulmaz.
- **Etkileşim sistemi:** dokun, sürükle, birleştir, envanter. Ortak bileşenler kullanılır; bölüm verisiyle bağlanır.
- **Çocuk davranışı:** adım tabanlı, deterministik durum makinesi. Zamanlı bölümde hareket süresi veriyle belirlenir.
- **Performans:** düşük-orta telefon. Az ışık, birleştirilmiş statik oda, sınırlı animasyon, gereksiz her-kare güncellemesi yok.
- **Ses:** dünya sesleri kaynağından (3B, izometrik kamerada hafif), arayüz ve müzik 2B.

## 12a. Arayüz (UI/UX) — karar 2026-12-13

- **İlke:** oyun mağazada yayınlanacakmış gibi ticari kalitede arayüzle geliştirilir; arayüz oyunun ilk izlenimidir (kullanıcı kararı).
- **Seçilen dil: "Tahta oyuncak"** (taslak: `Tasarim/UI_Taslaklar/tur2.html`, satır B):
  - Logo harfleri boyalı **tahta oyuncak küpler** (her harf ayrı renk, hafif eğik); "at Home" beyaz, koyu kahve kenarlı tombul yazı.
  - Paneller ve sayaçlar **ahşap damarlı**, koyu kahve (#5a2f12) kalın kenarlı; zemin sıcak bal rengi geçiş, arkada yavaşça dönen ışık hüzmeleri.
  - Düğmeler **tombul, parlak, basılabilir 3B**: üstte parlama, altta kalın gölge kenarı, beyaz yazı koyu kenarlı. Ana eylem yeşil ("Oyna", "Devam"), yardımcılar mavi/turuncu yuvarlak.
  - Yazı tipleri: **Lilita One** (başlık, düğme) + **Baloo 2** (gövde) — ikisi de OFL, Türkçe harfli.
- **Hareket ve his:** "Oyna" nabız atar ve parlama süpürmesi geçer; parıltılar; logo hafifçe yüzer; kalp simgesi atar. Bölüm sonunda yıldızlar sırayla zıplayarak gelir, ödül sayacı fırlar, konfeti yağar. Düğmeye basınca içe gömülme + yaylanma.
- **Ekranlar (ilk sürüm):** açılış/yükleme, ana menü (arkada canlı 3B oda), bölüm içi arayüz (duraklat, bölüm şeridi, can, hedef kartı, envanter tepsisi, ipucu), bölüm tamam, kaza (yanlış hamle), duraklat menüsü. Ayarlar en az ses/müzik/titreşim/dil ile.
- **Sayaçlar:** can (kalp) ve oyun içi para (altın) üstte, yanında "+" düğmesi.

## 13. İlk açılış

1. Kısa tanıtım: ev, meşgul ebeveyn, yaramaz bakışlı çocuk (birkaç saniye, atlanabilir).
2. Hemen 1. bölüm. Sürükleme oynanarak öğretilir.
3. Yeni etkileşim ilk gerektiği bölümde öğretilir.

## 14. Referanslar

Kopyalanmaz, yalnız ilke alınır:
- **Brain Test, Tricky Story:** kısa, ters köşe, ipucu ve reklam ekonomisi.
- **DOP, Save the Doge:** tek dokunuşla anlaşılan problem, komik sonuç.
- **Unpacking:** ev eşyalarıyla sıcak, kelimesiz hikâye anlatımı.
- **Hidden Through Time:** izometrik oda, keşif, gizli etkileşim.

## 15. Açık konular

1. Aile ve çocuk isimleri, evin ve ailenin kimliği.
2. 10 bölümün kesin çözümleri ve sırası (deneme sırasında).
3. Can, reklam ve satın alma değerleri (son ürüne doğru).
4. Çıkış kapsamı: kaç ev/dünya, kaç bölüm (deneme sonucuna göre).
5. Mağaza uyumluluğu, gizlilik, yaş derecelendirmesi (13+).
6. Dil tablosu biçimi: kendi basit tablomuz mu, Unity Localization paketi mi (paket onay ister).

## 16. Yol haritası (deneme sürümü)

| Adım | İş | Durum |
|---|---|---|
| 0 | Temiz proje, GDD, CLAUDE.md, Git | ✅ |
| 1 | Arayüz dili (HTML taslaklar) → "Tahta oyuncak" seçildi | ✅ |
| 2 | Kalan ekranların taslakları (açılış, bölüm haritası, duraklat, kaza, ayarlar) | ⏳ |
| 3 | Unity'de arayüz altyapısı: dikey ekran, güvenli alan, ortak 3B düğme/panel/şerit, yazı tipleri, geçişler, dil tablosu | |
| 4 | Ana menü (canlı 3B oda), açılış, ayarlar | |
| 5 | Bölüm içi arayüz + bölüm verisi (ScriptableObject) + çocuk adım sistemi + dokunma/sürükleme | |
| 6 | Bölüm 1–3, komik kaza ve bölüm tamam akışı (yıldız, konfeti) | |
| 7 | Varlık seçimi: oda, eşya, aile modelleri, Mixamo animasyonları | |
| 8 | Bölüm 4–10, envanter ve birleştirme, zamanlı bölüm | |
| 9 | İpucu, bölüm haritası, yerel kayıt, can sistemi (kapalı) | |
| 10 | Ses, his, son cilalama, deneme | |
