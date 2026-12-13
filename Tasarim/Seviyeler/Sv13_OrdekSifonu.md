# Sv13: Banyo, "Ördek Sifonu"

- **Yer:** Dünya 1 · Bölüm 2 "Öğle Telaşı", 13. seviye. **Tür:** Zincirleme. **Zorluk:** 5.
- **Fiil:** F10 Kaynağı kes (eşyayı alamazsın: suyu kes).
- **Kod:** `SahneKurucu.Dunya1_B2.cs` (`Sv13`, `B2VanaKur`, `B2OrdekGorselKur`). Yeni modeller `Esya/B2_SuVanasi`, `Esya/B2_AnaVana`, `Esya/B2_OrdekGorsel`; yeni simge `b2Ordek`.
- **Görev:** "Çocuk ördeğini sifonla denize gönderecek!" **Bitiş:** "Ördek evde kaldı, tesisat kurtuldu!" **Kamera:** BANYO · KAM 3.

## Güdü
Çocuk lastik ördeğini elinde tutuyor (`cocukElinde = B2_OrdekGorsel`). Ördeği sifonla "denize" gönderecek.

## Kural
Ördek çocuğun elinde: alınamaz, saklanamaz. Çare **suyu kesmek**. Banyoda iki vana var: klozetin yanındaki küçük ara musluk (yalnız sifon) ve lavabo dolabının içindeki ana vana (bütün banyo).

## Doğru çözüm
1. Klozetin yanındaki küçük vanayı kapat (`Dokunuldu klozetVanasi → kapali`; kol yatar, kapanır kalır). Plan: "Sifon boşa bastı: ördeği lavabodan gönderecek!"
2. Lavabo dolabının kapağını aç, içindeki kırmızı kollu ana vanayı kapat (`Dokunuldu anaVana → kapali`). Plan: "Musluk kupkuru: ördek lavaboda kuru kuru yüzüyor!" Çocuk lavaboya varır: **başarı**.

## Gizli çözüm (yıldız)
Daha baştan ana vanayı kapat: sifon da musluk da kuru (`kuruKlozet`, `gizli`). Ters düşünen oyuncu tek hamlede bitirir; ama ana vana kapalı dolapta, önce bulmak gerekir.

## Yanlış hamleler

| Hamle | Kaza | Not |
|---|---|---|
| Ruloyu çocuğa vermek | `rulo` | hemen |
| Tabureyi klozet kapağına koymak | `tabure` | ertelenir |
| Tabureyi çocuğa vermek (1. plan) | `tabure` | hemen |
| Tabureyi çocuğa vermek (2. plan) | `tabureLavabo` | hemen |
| Hiçbir şey yapmamak | `sifon` / `lavaboTasti` | ağır çekim biter |

Mantıklı ama eksik: yalnız klozet vanasını kapatmak (çocuk lavaboya yönelir). Lavabo dolabındaki yedek rulo işe yaramaz (aranan her yerde çözüm çıkmaz).

## Kazalar
- `sifon`: Gurul gurul! Ördek sifondan denize açıldı: vak... vak... gitti!
- `lavaboTasti`: Ördeği gidere tıktı, musluğu sonuna kadar açtı: lavabo taştı, banyo havuz!
- `rulo`: Ruloyu kaptı: ördeğe kâğıttan sal yaptı, sal da ördek de sifona! (rulo parçalanır)
- `tabure`: Tabureye çıktı, sifona tepeden bastı: ördek kaptan köprüsünden el salladı!
- `tabureLavabo`: Tabureyi lavaboya dayadı: musluk sonuna kadar, lavabo şelale oldu!

## İpucu
1. plan: klozet vanası parlar, "Klozetin yanındaki küçük vanayı kapat: sifonun suyu kesilsin."
2. plan: lavabo dolabı ve içindeki ana vana parlar (aralarında yol), "Lavabo dolabını aç, içindeki kırmızı kollu ana vanayı kapat."

## Ağır çekim
İki tehlike planında `agirCekim = 20`, `agirCekimMesafe = 2,5`, parmak ucu (`hizCarpani 0,8 / 0,85`).

## Yerleşim (Banyo, Seviye 6 ile aynı oda)
Klozet vanası arka duvarda, klozet ile lavabo arasındaki boşlukta, 22 cm'de (kameradan görünür; örgülü hortumu klozetin arkasına gider). Ana vana lavabo dolabının içinde arka duvarda (pirinç dikey boru, kırmızı kol, krem karton etiket); yanında bir yedek rulo. Rezervuarda rulo, lavaboda sabun (süs), ortada paspas, kapı yanında tabure. Çocuk (0,9; -0,7)'den klozete bakar.

## Yeni modeller
- **B2_SuVanasi** (ara musluk, 1,3 kat büyük): krom flanş, gövde ve somun, klozete giden gri örgülü hortum, arduvaz mavisi kol (dikey = açık, yatay = kapalı). `DokunEsya`, `tekSefer`.
- **B2_AnaVana**: 60 cm pirinç dikey boru, iki kelepçe, pirinç gövde, kırmızı uzun kol, krem karton etiket. `DokunEsya`, `tekSefer`.
- **B2_OrdekGorsel**: lastik ördeğin yalnız görüntüsü (çarpışma yok), çocuğun avucuna "Tutamak" noktasından oturur.

## Altı eksen
- **Core Gameplay:** eşya alınamaz; kaynak kesilir. İki katmanlı kaynak (yerel / ana) "küçük vana yetmez" sürprizini verir; gizli yol bilgiyi ödüllendirir.
- **Game Feel:** vana kolu yatarken punch + tık sesi + hafif titreşim (DokunEsya); kazalarda sarsıntı.
- **Level Design:** küçük vana göz önünde, ana vana kapalı dolapta (keşif katmanı); hedefler (klozet, lavabo) yan yana.
- **Game UX:** balonda ördek simgesi; kol yönü (dikey/yatay) açık/kapalıyı tek bakışta söyler.
- **Audio Design:** vana tıkı vananın yerinden 3B.
- **Polish:** vanalar bir kez kapanır, geri açılmaz (yanlışlıkla açıp kazaya düşmek yok).

## Test edilecekler
- Klozet vanası kameradan rahat görünüyor ve telefonda dokunuluyor mu?
- Lavabo dolabı açılınca ana vana görünüyor mu, kapağın arkasında kalmıyor mu?
- Çocuğun elindeki ördek doğru boyda ve avuçta mı?
