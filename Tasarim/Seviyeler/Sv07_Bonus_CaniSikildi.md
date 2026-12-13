# Sv07: Salon, "Bonus: Canı Sıkıldı"

- **Yer:** Dünya 1 · Bölüm 1 "Günaydın", 7. seviye (remiks, Bonus). **Tür:** Sıralı, çoklu doğru. **Zorluk:** 2 (nefes).
- **Fiil:** çoklu doğru (F4 ver, F2 + pil). Bilinen oda (Sv01/Sv02 salonu), yeni model yok; yeni simge `trambolin`.
- **Kod:** `SahneKurucu.Dunya1_B1.cs` (`Sv07`).

## Güdü
Çocuğun canı sıkılmış; ayaklarını sürüye sürüye (`hizCarpani 0,55`) kanepeye gidiyor: kanepeyi **trambolin** yapacak.

## Kural
Can sıkıntısı oyalanınca geçer. Üç ayrı şey oyalar; hangisi seçilirse seçilsin bölüm biter.

## Doğru yollar (en az biri)
1. **Ayıcık:** koltuktaki ayıcığı çocuğa ver (ya da önüne, yere / alçak bir yere koy) → koşup sarılır (`alir`).
2. **Küp:** yerdeki ya da masadaki bir küpü çocuğa ver → kule kurmaya oturur (`alir`).
3. **Gizli (yıldız):** sağ kanepe minderinin altındaki kumandayı bul, TV sehpasının çekmecesindeki pili tak, kumandaya dokun → çizgi film; çocuk TV'ye koşar (Sv01'in gizli yolu, Sv02'nin öğrettiği fiil).

## Yanlış hamleler (makul ama yanlış: oyalayacak şeyi çocuğun gittiği yere koymak)

| Hamle | Kaza | Not |
|---|---|---|
| Ayıcığı kanepeye koymak | `ayiKanepe` | ertelenir |
| Küpü kanepeye koymak | `kupKanepe` | ertelenir |
| Bir minderi çocuğa vermek | `yastikSavasi` | hemen |
| Pilsiz kumandayı çocuğa vermek | (yok) | çocuk istemez, başını sallayıp fırlatır |
| Hiçbir şey yapmamak | `trambolin` | ağır çekim biter |

Minderleri kaldırmak ceza değildir (kumanda aranırken minder yere konabilir).

## Kazalar
- `trambolin`: Boing boing! Kanepe trambolin oldu, minderler tavana!
- `ayiKanepe`: Ayıcığı kanepede buldu: ikisi birden hop hop zıpladı!
- `kupKanepe`: Küpler kanepede: her zıplayışta biri tavana uçtu!
- `yastikSavasi`: Minderi kaptı: yastık savaşı! Salonda minder kalmadı.

## İpucu
`ayi → cocuk`: "Koltuktaki ayıcığı çocuğa ver: sarılıp oyalansın." (en kısa yol; öbür yollar keşif için)

## Ağır çekim
`agirCekim = 20`, `agirCekimMesafe = 2,5`. Çocuk çok ağır yürüdüğü için oyuncunun fazladan zamanı var (bonus rahatlığı).

## Plan değişikliği / motor notu
Plan "süresiz, kazasız, x/3 bul sayacı" diyor (motor iyileştirmesi 6). Bu sayaç motorda yok; şimdilik üç `Basari` geçişi ve yavaş yürüyüşle "rahat bonus" hissi verildi. Sayaç eklenince seviye verisi değişmeden kullanılabilir.

## Altı eksen
- **Core Gameplay:** üç doğru, keşif ödülü (gizli TV yolu); yanlışlar mantıklı (oyuncağı kanepeye koymak).
- **Game Feel:** çocuk oyuncağa koşar, kucaklar, kameraya dönüp kıkırdar; TV parlar.
- **Level Design:** ayıcık sağda (koltuk), küpler önde (yer, masa), TV yolu arkada (minder altı + çekmece).
- **Game UX:** trambolin simgesi balonda; ipucu yalnız en kısa yolu gösterir, gizli yolu bozmaz.
- **Audio Design:** mevcut 3B sesler (adım, kıkır, TV tıkı).
- **Polish:** her yol tek geçişle biter; minder kaldırmak cezasız; vazo süs (kırılırsa yalnız hasar).
