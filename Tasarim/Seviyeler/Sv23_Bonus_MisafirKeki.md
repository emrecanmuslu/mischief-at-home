# Sv23R: Salon, Bonus "Misafir Keki"

- **Yer:** Dünya 1 · Bölüm 3 "Misafir Geliyor", 6. seviye (23, bonus). **Tür:** Sıralı. **Zorluk:** 3.
- **Fiil:** Çoklu doğru (kaldır / sakla / yerine başka bir şey ver / dikkatini dağıt).
- **Kod:** `SahneKurucu.Dunya1_B3.cs` (`Sv23`, `B3KekKur`); yeni model `Esya/B3_Kek`, yeni simge `kek`.

## Güdü
Masada misafir için yapılmış iki katlı, çilekli kek. Çocuk ona koşuyor.

## Kural
Çocuk keki yiyecek; ya kek ondan uzaklaşmalı ya da karnı başka bir şeyle doymalı ya da aklı başka yere kaymalı.

## Doğru çözümler (hepsi başarı)
1. Keki duvardaki rafa ya da yüksek bir yere kaldır.
2. Keki kapaklı dolaba koy, kapağı kapat.
3. TV sehpasındaki **elmayı** çocuğa ver: keki bırakır, elmayı alıp yer (`alir`).
4. **Gizli:** sehpa çekmecesindeki pili, kanepe minderinin altındaki kumandaya tak, kumandaya dokun → çizgi film başlar, çocuk televizyona koşar (kek unutuldu).

## Yanlış hamleler

| Hamle | Sonuç |
|---|---|
| Keki yere, kanepeye, dolabın üstüne, alçak bir yere koymak | bekleyen kaza `kekAlcak` |
| Keki çocuğa vermek | kaza, hemen `kekVer` |
| Kurabiyeyi çocuğa vermek ("tatlı ver, unutsun") | kaza, hemen `kurabiye` (iştahı açılır) |
| Hiçbir şey | `kekYedi` |
| Kek kırılırsa | `kirildi` |

## Kazalar
- `kekYedi`: Misafirden önce ilk tadım: yüzü krema, kek yarım!
- `kekAlcak`: Keki indirdin, o da "bana getirdiler" sandı: parmaklar kremada!
- `kekVer`: Keki kucağına verdin: misafire kalan, tabakta tek bir çilek!
- `kurabiye`: Kurabiye iştahını açtı: tatlının üstüne tatlı, kek dağıldı!
- `kirildi`: Kek yere kapaklandı: misafire "ters kek" ikram edilecek!

## İpucu
"Keki duvardaki rafa kaldır. Başka yollar da var!" (kek → raf)

## Yerleşim (Salon)
Masa (0,2; 0; -0,3), üstünde kek ve kurabiye. Raf sağ duvarda, kapaklı dolap sağ önde. Televizyon (0,98; 0; 2,27): pil çekmecede, elma sehpanın sağ ucunda. Kanepe (-0,6; 0; 1,9), kumanda sağ minderin altında. Çocuk sol önden (-1,9; 0; 1,0) koşar.

## Yeni model: B3_Kek
28 cm porselen ayaklı kek tabağı (profil çanak: ayak, sap, kenarlı tabak), iki kat pandispanya (12 ve 7,7 cm yarıçap), iki krema katmanı, kenarda sekiz krema damlası ve akıntı, tepede yapraklı üç çilek. Kırılgan (parçaları krema rengi), kucakla taşınır; rafa ve dolaba sığar.

## Altı eksen
- **Core Gameplay:** dört ayrı doğru yol; oyuncu kendi yolunu bulur, "kurabiye" mantıklı ama yanlış.
- **Game Feel:** kek kazalarında krema/parça saçılır; başarıda çocuğun kıkırtısı.
- **Level Design:** her çözüm odanın başka köşesinde (raf, dolap, TV sehpası, kanepe).
- **Game UX:** kek simgesi; ipucu "başka yollar da var" der.
- **Audio Design:** TV sesi televizyondan 3B.
- **Polish:** kek geri alınırsa bekleyen kaza düşer.

## Uyarlama notu
Bonus seviyeler için düşünülen "süresiz bonus" kipi motorda yok; ağır çekim (20 sn) diğer seviyelerdeki gibi kaldı.
