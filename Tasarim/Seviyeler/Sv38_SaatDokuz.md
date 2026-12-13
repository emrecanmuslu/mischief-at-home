# Sv38R: Salon, "Saat Dokuz" (nefes)

- **Tür:** Sıralı (remiks: F11 tersi + pil). **Zorluk:** Z5. **Gece.**
- **Kod:** `SahneKurucu.Dunya1_B5.cs` (`Sv38`).
- **Bileşen:** mevcut `Dunya/DuvarSaati.cs`, `Kumanda`, `Akvaryum`. Yeni model yok.

## Güdü
"Daha saat yedi!" Duvar saati pilsiz, 7'de durmuş. Çocuk televizyonu kendisi açmaya gidiyor.

## Çözüm
1. Televizyon sehpasının çekmecesindeki pili duvar saatinin pil yerine (`saatPil`) tak.
2. Saate dokunarak ilerlet: 8, 9. Kanepenin üstündeki uyku çizelgesi 9'u (ay) gösterir.
3. "Dokunuldu saat → 9": çocuk esner, kanepeye kıvrılır: **başarı**.

## Ters köşe tuzak
Sv02 alışkanlığı: pili kumandaya takıp kumandaya dokunmak burada çizgi film maratonudur (kaza, hemen).

## Gizli çözüm
Akvaryumun ışığını söndür (`akvaryumIsigi kapali`): balıklar bile uyudu, çocuk esner.

## Yanlış hamleler

| Hamle | Kaza | Metin |
|---|---|---|
| Süre dolar | `tvKendi` | Televizyonu kendisi açtı: ses sonuna kadar, bütün apartman uyandı! |
| Kumandayı çalıştırmak | `tv` (hemen) | Kumanda çalıştı, çizgi film başladı: gece yarısı maratonu! |
| Kumandayı vermek | `kumandaVer` (hemen) | Kumandayı kaptı: "Bir bölüm daha!" Kanal kanal gezdi, uyku kaçtı. |
| Pili vermek | – | Çocuk istemez, fırlatır. |

## Altı eksen
- **Core Gameplay:** Bilinen pil fiilinin tersi; tek pil, iki aday (saat mi kumanda mı). Final (Sv40) öncesi pil kararını ısıtır.
- **Game Feel:** Saat akrep-yelkovanla döner, tikler, 9'da çalar.
- **Level Design:** Saat ve çizelge kanepenin üstünde yan yana; televizyon sağda, kumanda ortada masada (göz önünde tuzak).
- **Game UX:** İpucu: pil → saatPil, sonra "çizelgedeki saate getir". Simge `b5Saat`.
- **Audio Design:** Saat tik sesi 3B (duvardan), çalar ses.
- **Polish:** Nefes seviyesi: ağır çekim var ama yol kısa ve açık.
