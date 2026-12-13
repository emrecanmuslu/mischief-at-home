# Sv24F: Koridor, "Zil Çaldı!" (Bölüm 3 finali)

- **Yer:** Dünya 1 · Bölüm 3 "Misafir Geliyor", 8. seviye (24, final). **Tür:** Zincirleme. **Zorluk:** 7 (bölümün en zoru).
- **Fiil:** Zincir: terlik → ruj/defter → kapı kilidi (Sv21 + Seviye 4 + Sv19 birleşir).
- **Kod:** `SahneKurucu.Dunya1_B3.cs` (`Sv24`, `B3InterkomKur`, `B3KapiZiliKur`); bileşenler `B3_Zil.cs`, `B3_Giyilir.cs`, `B3_KapiKilidi.cs`. Yeni modeller `Mobilya/B3_KapiZili`, `Mobilya/B3_Interkom`; yeni simge `zil`.

## Güdü
Bölüm açılırken kapı zili "din-don" çalar (zilin yerinden, 3B). Misafir geldi! Çocuk yalınayak, elinde annesinin rujuyla kapıya koşuyor.

## Zincir (dört adım, her adımda yeni 20 sn ağır çekim)
1. **terlik** — yalınayak kapıya. Kedili terlikleri (konsol üst çekmece) ver → çocuk terlikleri ayağına geçirir (`B3_Giyilir`: ayağının dibine hoplar, "pıt pıt", görünmez olur). Plan: "Terlikler ayakta! Şimdi rujla duvara 'Hoş geldiniz' yazacak."
2. **duvar** — rujla duvara yazacak. Resim defterini (konsol alt çekmece) çizim yerine as → kâğıda yazar. Plan: "Kâğıda kocaman bir 'Hoş geldiniz' yazdı! Şimdi kapıyı açmaya koşuyor."
3. **kapi** — kapıyı açmaya koşuyor. Anahtarı kilide tak → kilitlenir. Plan: "Kapı kilitli! Ama anahtar kilitte: çevirmeye gidiyor."
4. **anahtar** — anahtarı askıya as: **başarı**.

## Gizli çözüm (yıldız; kapı adımlarında)
Kapının yanındaki **interkoma** dokun: ışığı yanar, vızıldar → "İnterkom vızıldadı! Koşup misafirle konuşacak." Çocuk interkoma koşar: **gizli başarı**. (Not: interkoma daha önceki adımlarda dokunulduysa kapı adımına gelince bu yol hemen geçerli olur.)

## Yanlış hamleler

| Hamle | Adım | Sonuç |
|---|---|---|
| Babanın terliğini vermek | 1 | kaza, hemen `babaTerlik` |
| Ördekli terliği vermek | 1–4 | ret (fırlatır) |
| Annenin el çantasını vermek | hepsi | kaza, hemen `elCantasi` |
| Anahtarı kilitlemeden askıya asmak | 3 | kaza, hemen `acikKapi` |
| Anahtarı çocuğa vermek | 3, 4 | kaza, hemen `anahtarVer` |
| Anahtarı kilitten alıp yere koymak | 4 | bekleyen kaza `anahtarYerde` |
| Hiçbir şey | 1 / 2 / 3 / 4 | `yalinayak` / `duvar` / `kapiActi` / `kilitActi` |

## Kazalar
- `yalinayak`: Yalınayak kapıyı açtı: misafir önce çocuğun çamurlu ayaklarıyla tanıştı!
- `babaTerlik`: Babasının terlikleriyle kapıya kaydı: misafiri paspasla karşıladı!
- `elCantasi`: Annenin çantasından pudra fışkırdı: misafiri pembe bir bulut karşılayacak!
- `duvar` (Çizim, karalama): Duvara kocaman kırmızı "HOŞGELDİNİZ" yazdı. Biraz eğri ama çok samimi!
- `kapiActi`: Kapıyı ardına kadar açtı: misafir yerine komşunun kedisi içeri daldı!
- `acikKapi`: Anahtar askıda ama kapı açıktı: çocuk misafiri merdivende karşıladı!
- `kilitActi`, `anahtarYerde`, `anahtarVer`: Sv19 ile aynı.

## İpucu
1: "Önce terlik: kedili terlikler konsolun üst çekmecesinde." · 2: "Konsolun alt çekmecesindeki resim defterini duvara as: kart ona yazılsın." · 3: "Konsoldaki anahtarı kapının kilidine tak." · 4: "Anahtarı kilitten çıkar, sağ duvardaki askıya as."

## Yerleşim (Koridor)
Konsol: üst çekmecede kedili terlik (durum "giyilir"), alt çekmecede resim defteri, üstünde el çantası, anahtar, kaktüs. Ördekli ve babanın terlikleri yerde. Kapı zili arka duvarda kapının solunda (-0,85; 2,1; 2,8), interkom kutusu süs interkomun üstünde (0,95; 1,45; 2,76). Kilit kapıda, askı sağ duvarda, kedi resmi, portmanto, ayakkabılık. Çocuk (-0,35; 0; -1,6), elinde ruj.

## Yeni modeller
- **B3_KapiZili:** eski tip din-don zili: 20 x 11 cm ceviz kutu, ızgara, altında iki pirinç boru. `B3_Zil` açılışta bir kez çalar (iki tonlu Isilti, kutu sarsılır).
- **B3_Interkom:** görünmez dokunma kutusu + ışık (kapalı koyu, açık yeşil); `DokunEsya` (`interkom`, tek sefer) + `B3_Zil` (vızıltı: üç kısa tık).
- **B3_Giyilir.cs:** yerleşim durumu "giyilir" olan terlik çocuğa verilince ayağına geçer.

## Altı eksen
- **Core Gameplay:** bölümde öğretilen üç bilgi (doğru terlik, kâğıt, kilit + askı) tek zincirde; her adım yeni ağır çekim.
- **Game Feel:** zil "din-don", terlik "pıt pıt", kilit "çat-çut", karalama.
- **Level Design:** her adımın eşyası konsolda ama farklı gözde; hedefler koridorun iki ucunda (kapı, çizim yeri), oyuncu koridoru boydan kullanır.
- **Game UX:** zil → ruj → kapı simgeleri balonda; her adımda plan yazısı.
- **Audio Design:** zil ve interkom kendi yerlerinden 3B; kilit sesleri kilitten.
- **Polish:** kapı adımında kilit önceden takılmışsa adım hemen geçer; terlik giyilince görünmez olur, sahnede asılı kalmaz.

## Uyarlama notu
Plan "terlik → ruj/defter → kapı kilidi". Ruj adımı Seviye 4'ün kâğıt fikriyle yapıldı (defteri as: misafire kart). Kapı adımı Sv19'daki gibi iki parçalı (kilitle + anahtarı as): toplam dört ağır çekim. Terliği "giydirmek" için küçük bir bileşen (`B3_Giyilir`) eklendi.
