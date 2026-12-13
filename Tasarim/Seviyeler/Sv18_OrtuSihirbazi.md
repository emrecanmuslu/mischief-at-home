# Sv18: Salon, "Örtü Sihirbazı"

- **Yer:** Dünya 1 · Bölüm 3 "Misafir Geliyor", 1. seviye (18). **Tür:** Zincirleme. **Zorluk:** 4.
- **Fiil:** F13 Hazırla (sahneyi çocuğun planına hazırla: önce masayı boşalt, sonra çeksin).
- **Kod:** `SahneKurucu.Dunya1_B3.cs` (`Sv18`, `B3OrtuluMasaKur`, `B3CayTepsisiKur`, `B3SihirSapkasiKur`); bileşen `Kod/Dunya/Seviye/B3_Ortu.cs`. Yeni modeller `Mobilya/B3_OrtuluMasa`, `Esya/B3_CayTepsisi`, `Esya/B3_SihirSapkasi`; yeni simge `sapka`.

## Güdü
Televizyonda sihirbaz görmüş: "Örtüyü bir çekişte çekeceğim, masadakiler yerinde kalacak!" Misafir için kurulmuş masada çay tepsisi (dört bardak) ve vazo var.

## Kural
Çocuk örtüyü **mutlaka** çekecek (engellenmez). Örtüyü çektiğinde masada ne varsa uçar. Masa boşsa numara "tutar". Kaldırılan eşya çocuğun yetişemeyeceği yerde olmalı (erişim kuralı: 1,2 m altı alçak).

## Doğru çözüm (iki adım, sıra serbest)
1. Vazoyu rafa ya da kapaklı dolaba (kapağı kapat) kaldır → plan "Vazo kurtuldu! Çay tepsisi hâlâ örtünün üstünde." (yeni 20 sn)
2. Tepsiyi öbür güvenli yere kaldır → plan "Masa bomboş: sihirbaz sahnede, örtüye koşuyor!" → çocuk koşar, örtüyü bir hamlede çeker: örtü havada dalgalanıp yanına süzülür, konfeti: **başarı**.

Raf tek nokta yuva: ikisi rafa sığmaz; biri rafa, öbürü dolaba (ya da başka bir yüksek yere). Oyuncuyu iki ayrı güvenli yer aramaya iter.

## Gizli çözüm (yıldız)
Kapaklı dolabın içindeki **sihirbaz şapkasını** çocuğa ver: örtüyü unutur, şapkayı alıp içinden tavşan çıkarmaya uğraşır (`alir`).

## Zincir
`sihir` → (tepsi gitti) `vazoKaldi` / (vazo gitti) `tepsiKaldi` → `gosteri` (başarı). Her ara adımda yeni 20 sn ağır çekim.

## Yanlış hamleler

| Hamle | Durum | Sonuç |
|---|---|---|
| Tepsiyi/vazoyu yere, kanepeye, dolabın üstüne (0,95 m), alçak bir yere koymak | sihir, kaldı | **bekleyen kaza** `tepsiAlcak` / `vazoAlcak` (geri alınırsa düzelir) |
| Tepsiyi çocuğa vermek | hepsi | **kaza, hemen** `tepsiVer` |
| Vazoyu çocuğa vermek | hepsi | **kaza, hemen** `vazoVer` |
| Kaldırılanı örtüye geri koymak | vazoKaldi, tepsiKaldi | **bekleyen kaza** `ortuCek` |
| Hiçbir şey | sihir / vazoKaldi / tepsiKaldi | `ortuCek` / `ortuVazo` / `ortuTepsi` |
| Bir eşya kırılırsa | hepsi | `kirildi` |

## Kazalar
- `ortuCek`: Abrakadabra! Örtü geldi, tepsi ile vazo halıya uçtu: şıngır mıngır! (B3_Ortu örtüyü çocuğa doğru söker, masadakiler hoplar; vazo kırılır)
- `ortuVazo`: Tepsi kurtuldu ama vazo örtüyle birlikte uçtu: alkış yerine çat!
- `ortuTepsi`: Vazo kurtuldu ama tepsi takla attı: dört bardak, dört parça!
- `tepsiAlcak`: Tepsiyi buldu: "Garson oldum!" İki adım attı, çaylar halıya döküldü.
- `vazoAlcak`: Vazoyu sihir şapkası sandı: ters çevirdi, tavşan yerine su çıktı, sonra çat!
- `tepsiVer`: "Şimdi tepsiyi yok edeceğim!" Havaya attı… gerçekten yok oldu: paramparça.
- `vazoVer`: Vazoyu sihirli değnek yaptı, salladı, salladı: büyü tuttu, vazo uçtu!
- `kirildi`: Şıngır! Misafir gelmeden ilk kırık çıktı.

## İpucu
`sihir`: iki adım — "Vazoyu duvardaki rafa kaldır." (vazo → raf), "Çay tepsisini sağdaki dolaba koy, kapağını kapat." (tepsi → dolapIci). Ara durumlarda yalnız kalan eşyanın adımı.

## Yerleşim (Salon)
Örtülü masa ortada (0,5; 0; -0,2): tepsi solda (açı 90, uzun kenarı z boyunca), vazo sağda; örtünün üst yüzü 0,732 m. Raf sağ duvarda (2,35; 1,4; 0,5), kapaklı dolap (2,27; 0; -1,3) içinde şapka. Kanepe (ayıcık seyirci), koltuk, lamba, tablo. Çocuk sol önden (-1,8; 0; 0,9) gelir.

## Yeni modeller
- **B3_OrtuluMasa:** 110 x 70 masa (üst 0,72), krem keten örtü 118 x 78, 24 cm etek, kiremit kenar şeridi, ortada baklava nakış, köşelerde püskül. Örtünün üst yüzü çarpışır; etekler süs. Serbest yuva `ortu` (hedef); kökte `B3_Ortu` (`ortuKaza`).
- **B3_CayTepsisi:** 42 x 28 bakır tepsi, kenar ve kulplar; tabaklarıyla dört ince belli çay bardağı (çay dolu, profil çanak), kapaklı şekerlik, kaşıklar. Kırılgan, kucakla taşınır.
- **B3_SihirSapkasi:** kömür grisi silindir şapka (kenar 28 cm), koyu kırmızı bant, kenarında siyah-beyaz değnek.
- **B3_Ortu.cs:** kazada (Karalama kalıbı, `nereye`) çocuk varınca örtüyü söker, masadakileri hoplatır; başarıda masa boşsa ve çocuk dibindeyse örtüyü bir hamlede çeker (havada dalgalanır, konfeti, Konfeti + Isilti sesleri masadan 3B). Update yok.

## Altı eksen
- **Core Gameplay:** iki eşya, iki ayrı güvenli yer; sıra serbest ama ikisi de şart. Gizli şapka "çocuğun derdi sihir" okumasını ödüllendirir.
- **Game Feel:** kazada örtü sökülür, eşyalar hoplar; başarıda örtü havada dalgalanır, konfeti, titreşim.
- **Level Design:** güvenli yerler odanın sağında, çocuk soldan gelir; masa ortada, kamera her şeyi görür.
- **Game UX:** şapka simgesi balonda; her ara adımda plan yazısı neyin kaldığını söyler.
- **Audio Design:** örtü hışırtısı (Sur), şıngırtı (kırılma), konfeti sesi masadan 3B.
- **Polish:** eşya geri alınırsa bekleyen kaza düşer; gösteri yalnız masa gerçekten boşsa oynar.

## Uyarlama notu
Plan "önce masayı sen boşalt (tepsi + vazo), sonra çeksin". Uygulanabilirlik için masaya özel bir örtülü masa modeli (KayKit masa ölçülemiyor) ve kazayı oynatan küçük bir bileşen eklendi; fikir ve zorluk aynı.
