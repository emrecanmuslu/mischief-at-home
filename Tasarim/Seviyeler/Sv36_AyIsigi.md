# Sv36: Çocuk odası, "Ay Işığı"

- **Tür:** Sıralı. **Zorluk:** Z6. **Fiil:** F17 (ışık / gölge). **Gece.**
- **Kod:** `SahneKurucu.Dunya1_B5.cs` (`Sv36`).
- **Bileşen:** `Dunya/Seviye/B5_DuvarAyi.cs`, `Dunya/Seviye/B5_FenerIsigi.cs`. Prefablar: `Esya/B5_Fener`, `Esya/B5_AyKapagi`, `Mobilya/B5_DuvarAyi`, `Oyuncak/B5_AyYastigi`.

## Güdü
Çocuk ayı görmek istiyor: pencerenin altındaki sandalyeye çıkıp pencereyi ardına kadar açacak (buz gibi rüzgâr).

## Çözüm (feneri ay projektörüne çevir)
1. Yatak yastığının altındaki pili komodindeki fenere tak (`fenerPil`).
2. Çekmeceli dolabın orta çekmecesindeki ay kapağını fenerin camına tak (`fenerKapak`). Kapak fenerin başlığı olur.
3. Fenere dokun: huzme arka duvara döner, duvarda hilal ay doğar ("Dokunuldu duvarAyi → ay"). Çocuk yatağından seyreder: **başarı**.

## Gizli çözüm
Kedi kulesinin tepesindeki (1,5 m) peluş ay yastığını çocuğa ver: kendi ayı kucağında.

## Yanlış hamleler

| Hamle | Sonuç | Metin |
|---|---|---|
| Süre dolar | `pencere` | Sandalyeye çıkıp pencereyi açtı: ay yerine buz gibi rüzgâr, perdeler uçtu! |
| Kapaksız feneri yakmak | `gunes` (bekleyen; kapak takılıp fener yeniden yakılırsa düzelir; ağır çekimdeyse hemen) | Duvarda koca bir güneş! "Sabah oldu!" deyip yatakta kahvaltı dansı. |
| Ay kapağını çocuğa vermek | `korsan` (hemen) | Ay kapağını göz bandı yaptı: "Korsan kaptan!" Sandalyeden pencereye tırmandı. |
| Sönük feneri vermek | erken | – |

## Altı eksen
- **Core Gameplay:** Sv34'teki fener bilgisinin geliştirilmesi: aynı fener, yeni amaç. Kapaksız ışık "mantıklı ama yanlış".
- **Game Feel:** Ay yavaşça belirip büyür (OutBack), hafif ışık açılır, yıldız zerreleri; kapaksız ışık yuvarlak sarı leke.
- **Level Design:** Pil yatakta, kapak dolapta, fener komodinde: üç köşe. Ay arka duvarda yatağın üstünde, kameradan görünür.
- **Game UX:** Üç ipucu adımı (pil, kapak, dokun). Kapak yuvasında sarı işaret.
- **Audio Design:** Kapak takma sesi, ay doğarken ışıltı (3B, duvardan).
- **Polish:** Kapak takılınca eşya kaybolur, fenerin başlığı belirir (iç içe geçme yok). Kapak yanık fenere sonradan takılsa da ay doğar.
