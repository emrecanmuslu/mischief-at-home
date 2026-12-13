# Sv32F — Bahçe: "Yağmur Geliyor" (Bölüm 4 finali)

**Oda:** Bahçe · **Tür:** Zincirleme (3 adım, her adım yeni 20 sn ağır çekim) · **Zorluk:** 8 (bölümün en zoru) · **Tarih:** 2026-12-14

## Yaramazlık
Gök kararıyor, uzakta gök gürlüyor, yağmur çiseleyip bastırıyor. Çocuk çamura dalmak için fırsat kolluyor; her adımda yeni bir plan.

## Kural
- Yağmurda dışarıda kalan her şey ıslanır ve çamurlanır; içerisi (hol) kuru.
- Çamurlu ayak halıyı kirletir, paspasta temizlenir (Seviye 7). Kapı kolu çocuğun boyunda (kapamak işe yaramaz).
- Kedi oyuncağın peşinden gider (yumak).

## Doğru çözüm (3 adım)
1. **Çarşaf:** çocuk ipteki çarşafı çekip pelerin yapacak. Çarşafı tut (mandallar açılır, bohça olur), **çamaşır sepetine** (ya da içeri, hole) koy.
2. **Paspas:** "Yağmur bastırdı!" çamurlu ayaklarla eve koşar. Banktaki **paspası kapının önüne** koy; çocuk üstünde durup ayaklarını siler.
3. **Kedi:** "Kedi yağmurda!" onu kovalayıp çamura dalacak. Banktaki **yumağı açık kapıdan içeri, hole at**: kedi peşinden girer, çocuk da peşinden (kuru). Başarı.

Erken doğru hamle kaza değildir: paspas ya da yumak önceden doğru yerdeyse çocuk şaşırır, devam eder; sırası gelince sayılır (adım atlanır).

## Gizli çözüm (yıldız)
3. adımda sepetteki **havluyu** çocuğa ver: kediyi havluya sarıp içeri taşır.

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Çarşafı yere / kuma / tarha koymak | Üstüne basar, çamur kızağı (varınca) | `sv32.kaza.carsafCamur` |
| Çarşafı denizliğe / yükseğe koymak | Islak çarşaf kayar, başına düşer: çamurdaki hayalet (varınca) | `sv32.kaza.hayalet` |
| Çarşafı çocuğa vermek / geç kalmak | Pelerin, süper kahraman çamura | `sv32.kaza.pelerin` |
| 2. adımda havlu vermek | Havlu çamur rengi, ayaklar yine çamurlu (hemen) | `sv32.kaza.havluCamur` |
| Kapıyı kapatmak | Açar, çamurla içeri | `sv32.kaza.kapiCamur` |
| Paspas yok / geç kalmak | Halıda çamur patikası | `sv32.kaza.camurHali` |
| Yumağı dışarı (yer, kum, tarh, sepet) atmak ya da çocuğa vermek | Kedi yumakta, çocuk kedide, hepsi çamurda (hemen) | `sv32.kaza.yumakCamur` |
| Kediye bir şey yapmamak | İki çamur topu | `sv32.kaza.kediCamur` |

## Keşif / bulmaca katmanı
- Üç adım üç ayrı kural kullanır: koruma (sepet), Seviye 7'nin paspası, kedi + oyuncak.
- Yumak ve paspas aynı bankta: oyuncu hangisinin ne zaman gerektiğini çözer (erken koymak serbest, yanlış yere koymak kaza).
- İçerisi (hol) bu seviyede eşya alanı: bölüm sınırı z 3,7'ye kadar.

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `carsaf` (0,8 hız; ağır çekim 20 sn / 2,0 m) | carsaf → varınca `pelerin` | carsaf→sepet/evIci → `eve`; carsaf→yer/alcak/kum/tarh → `carsafCamur`; carsaf→denizlik/yuksek → `hayalet`; carsaf→cocuk → `pelerin` (hemen); paspas→kapiOnu, yumak→evIci erken |
| `eve` (koşar; ağır çekim 20 sn / 2,5 m) | kapi → varınca `camurHali` | paspas→kapiOnu/cocuk → `silin`; havlu→cocuk → `havluCamur` (hemen); kapi `kapali` → `kapiCamur`; yumak→evIci erken |
| `silin` (bekler) | paspas | paspas `silindi` → `kedi` |
| `kedi` (koşar; ağır çekim 20 sn / 2,5 m) | kedi → varınca `kediCamur` | yumak→evIci → `icerde`; havlu→cocuk → başarı (gizli, alır); yumak→cocuk/yer/alcak/kum/tarh/sepet → `yumakCamur` (hemen) |
| `icerde` (koşar) | kedi → başarı | — |

İpuçları: carsaf → sepet; paspas → kapiOnu; (silin: bekle); yumak → evIci.

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| carsaf (`Esya/B4_Carsaf`, yerinde sabit) | ip (2,06; 1,39; -0,3) | sepet / evIci |
| paspas | bank | kapiOnu / cocuk |
| yumak | bank | evIci |
| havlu | sepet üstü | cocuk (yalnız 3. adımda, gizli) |

## Yerleşim
`Esya/B4_Yagmur`, çamaşır ipi + çarşaf, sepet (1,2; 0,35; 10°) + `B4_SepetYeri` + havlu, bank + paspas + yumak, kedi (-1,75; 0,01; 0,75; 120°, oturuyor),
`B4_EvIci` (-0,9; 0,016; 3,3), çamur işareti (`Sv8Isaret`, "camur"), tarh yuvası, kum havuzu + kova, `Esya/B4_BahceYagmur`. Çocuk (-0,6; -0,3), 90°.

## Çalışma zamanı
- `B4_Yagmur`: 26 sn'de güneş %50'ye, ortam ışığı maviye ve %68'e iner (tek döngü yazar); 11 sn'de bir uzakta şimşek (ışık parlaması) ve
  1,2 sn sonra uzak, kalın gümbürtü (3B, 60 m erişim); 40 damlalık havuz çiseleyerek devreye girer, yerde sıçramalar giderek sıklaşır.
  Bölüm kapanınca ışık eski haline döner.
- `B4_Carsaf`: ipte dalgalanır; tutulunca bohçaya döner (çarpıştırıcı küçülür, serpinti, hışırtı).
- `B4_Bahce` (paspasIzle): paspas yere konunca çocuk üstünde 0,6 sn durunca çamur paspasa döner, "silindi" 0,5 sn arayla yayınlanır.

## Riskler
- Hol eşya alanı açık: eşyalar evin duvarına doğru sürüklenebilir (duvar çarpıştırıcısı durdurur).
- Damlalar duvarın içinden geçmez (alan z ≤ 2,25), ama banka/ipe düşen damla yere kadar iner (stilize kabul).
