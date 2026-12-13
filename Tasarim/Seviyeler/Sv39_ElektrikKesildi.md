# Sv39: Koridor, "Elektrik Kesildi"

- **Tür:** Zincirleme, 2 halka. **Zorluk:** Z7. **Fiil:** F17 + F10. **Gece, karanlık.**
- **Kod:** `SahneKurucu.Dunya1_B5.cs` (`Sv39`).
- **Bileşen:** `Dunya/Seviye/B5_Karanlik.cs`, `B5_FenerIsigi.cs`. Prefablar: `Esya/B5_ElektrikKesik`, `Esya/B5_SigortaKutusu` (şalter aşağıda), `Esya/B5_Fener`.

## Güdü
Elektrik kesildi, koridor zifiri karanlık (`B5_Karanlik` gece ışığını ayrıca kısar). Çocuk korkuyla dış kapıya gidiyor: komşunun zilini çalacak.

## Zincir (her halka yeni 20 sn ağır çekim)
1. **Fener.** Konsolun üst çekmecesinde fener, alt çekmecesinde pil. Pili fenere tak, fenere dokun. Huzme yanar; karanlıkta seçilemeyen (dokunulamayan) sigorta kutusu ışıkta belirir, parlar. Ardından 2. plan: çocuk şalteri kendisi kaldırmak için ayakkabılığa tırmanacak.
2. **Şalter.** Sigorta kutusunu aç (kamera yaklaşır), kırmızı şalteri kaldır ("Dokunuldu salter → acik"). Ampuller iki kez göz kırpar, ev aydınlanır (`BolumYoneticisi.IsiklariAc`). Çocuk esneyerek odasına gider: **başarı**.

## Gizli çözüm (2. halka)
Yanan feneri çocuğa ver: ışık elinde, korkmaz, gider yatar.

## Yanlış hamleler

| Hamle | Sonuç | Metin |
|---|---|---|
| Süre dolar (1) | `kapi` | Karanlıkta dış kapıyı açtı: pijamayla komşunun zilini çaldı, ding dong! |
| Pili vermek | `pilVer` (hemen) | Pili cebine attı: "Bu benim uğurlu taşım!" Karanlıkta kapıya koştu. |
| Sönük feneri vermek | erken | – |
| Fenersiz kutuya dokunmak | etkisiz (kutu karanlıkta seçilemez) | – |
| Süre dolar (2) | `tirmanma` | Ayakkabılığa tırmandı, şaltere uzandı: ayakkabılar şelale gibi döküldü! |

## Ayar düğmeleri
`B5_Karanlik.gunesCarpan` (0,3) ve `ortamCarpan` (0,45): karanlığın koyuluğu. Telefon testinde konsol seçilemeyecek kadar koyuysa artırılır.

## Altı eksen
- **Core Gameplay:** Bölümün finale hazırlığı: ışık (F17) kapıyı açar, kaynak (F10) sorunu çözer. Fener bir araç, şalter asıl çözüm.
- **Game Feel:** Karanlık, huzme kutuya döner, kutu parlar; şalterde ampuller göz kırpar, ev aydınlanır.
- **Level Design:** Fener ve pil uzakta (konsol, dış kapı yanında), kutu yakında (ayakkabılığın üstünde, 1,55 m: çocuk yetişemez, tırmanır).
- **Game UX:** Plan yazısı ikinci tehlikeyi söyler. İpucu çekmeceleri ve kutuyu parlatır.
- **Audio Design:** Fener tıkı, kutu belirince ışıltı (3B), şalter tıkı, ampul çıtırtısı tavandan.
- **Polish:** Karanlık bölüm yeniden kurulunca sıfırlanır (BolumYoneticisi.IsigiAc). Kutu çarpıştırıcıları yalnız fenerle açılır.
