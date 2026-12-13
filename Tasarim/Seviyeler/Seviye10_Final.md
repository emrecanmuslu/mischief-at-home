# Seviye 10 (final): Çocuk odası, "Uyku vakti firarı"

- **Tür:** Zincirleme, 3 halka. **Zorluk:** en zor.
- **Kod:** `SahneKurucu.Seviye08_10.cs` (`Seviye10`).
- **Bileşen:** `Dunya/DuvarSaati.cs`.

## Güdü
Uyku vakti geldi ama çocuğun aklında üç plan var. Bir plan bozulunca hemen sıradakine geçer. Her plan yeni bir 20 saniyelik ağır çekim başlatır.

## Zincir
1. **Kurabiye.** Pencere altındaki dolabın üstünde (0,95 m) bir teneke kurabiye kutusu durur.
   - Çözüm: kutuyu kedi kulesinin tepesine (1,5 m), yükseğe ya da kapalı dolaba kaldır. Ardından 2. plan başlar.
2. **Pencere.** Çocuk dolaba tırmanıp pencereyi açacak, yıldızlara bakacak.
   - Pencere anahtarı kedi kulesinin tepesindedir.
   - Çözüm: anahtarı pencere kolunun kilit deliğine bırak (`pencereKilidi`). Ardından 3. plan başlar.
3. **Gece lambası.** Çocuk prizdeki bulut lambayı söküp yatağa götürecek.
   - Yastığın altında çocuğun gizli el feneri vardır, ama pili yoktur.
   - Yedek pil kapaklı dolabın içindedir.
   - Çözüm: pili fenere tak ve fenere dokun. Fener renk renk yanar, çocuk koşar, feneri alıp sarılır: **başarı**.

## Gizli çözüm (yıldız, her halkada geçerli)
Duvar saatinin pili bitmiş, saat 7'de durmuş. Uyku çizelgesi de "saat 9 = uyku" der (saatin 9 yerinde ay vardır).
Pili saate tak ve saate dokunarak saati 9'a getir. Çocuk esner ve yatağına gider.
Odada **tek pil** vardır: ya fener ya saat. Hangisine harcanacağı oyuncunun seçimidir.

## Yanlış hamleler

| Hamle | Kaza | Metin |
|---|---|---|
| Kurabiyeyi yere, halıya ya da açık dolaba koymak, ya da çocuğa vermek | `kurabiyeAlcak` | Kutu yetişilecek yerdeydi: halı kırıntı tarlası oldu! |
| Kurabiyeyi yatağa koymak | `kurabiyeYatak` | Yatakta kurabiye partisi: çarşaf kırıntı denizi! |
| Anahtarı çocuğa vermek | `anahtarVer` (hemen) | Anahtar çocukta: kilidi kendisi açtı, terlikler bahçeye uçtu! |
| Süre dolar (1. plan) | `kurabiye` | Kutuya uzandı, kapak fırladı: kurabiye yağmuru! |
| Süre dolar (2. plan) | `pencere` | Dolaba tırmandı, pencereyi ardına kadar açtı: rüzgâr perdeleri uçurdu! |
| Süre dolar (3. plan) | `lambaSokuldu` (Sigorta efekti) | Pıt! Gece lambasını prizden çekerken sigorta attı: oda zifiri karanlık! |

## Eşya × yer (1. plan)

| kurabiye → | kule / yuksek / dolapKapali | yer / hali / alcak / dolap / dolapIci | yatak | cocuk |
|---|---|---|---|---|
| sonuç | → pencere | kaza kurabiyeAlcak | kaza kurabiyeYatak | kaza (hemen) |

## Altı eksen
- **Core Gameplay:** Üç halkalı bir baskı var. Pil konusunda bir kaynak kararı verilir. Anahtar kulededir, bu yüzden 1. plan sırasında kule hem çözüm hem de keşif yeridir.
- **Game Feel:** Her halkada ağır çekim vardır. Fener renk değiştirir, saat akrep yelkovanla döner ve tikler, 9'da çalar. Sigorta kazasında oda kararır.
- **Level Design:** Arka duvar kurabiye, pencere ve kule çevresinde döner. Yatak başında saat ve çizelge vardır, her şey birbirine bağlıdır.
- **Game UX:** Her halkanın ipucu alanı dolu. Saat ve fener pili için yuva işaretleri var. Çizelge dil bağımsızdır.
- **Audio Design:** Saat tik sesi (3B), pil takma sesi, kapak sesi.
- **Polish:** Kedi ve yumak canlılık katar, çözümü değiştirmez. Masa lambası kırılabilir, bu yüzden "Temiz ev" yıldızı riske girer.
