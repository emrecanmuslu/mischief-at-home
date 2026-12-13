# Sv26 — Bahçe: "Kum Havuzu"

**Oda:** Bahçe (`Oda/Bahce`) · **Tür:** Sıralı · **Zorluk:** 4 (2 adım + yanlış sıra tuzağı) · **Fikir:** F2 (dikkati başka yere çek) + F12 (kapalıyı aç) · **Tarih:** 2026-12-14

## Yaramazlık
Çocuğun elinde bir el küreği var; gözü evin dibindeki çiçek tarhında. Papatyaları kazacak. Tarha 2,5 m kala **20 sn ağır çekim**.

## Kural (oyuncunun çıkaracağı mantık)
- Çocuk kazmak istiyor: kazacak daha iyi bir yer verirsen (kum) oraya gider.
- Kum havuzu brandayla örtülü: önce açılmalı. Ama kumda **kova** yoksa kale olmaz, sıkılıp tarha döner.
- Yani: önce branda, sonra kova (kuma).

## Doğru çözüm (2 adım)
1. **Brandaya dokun.** Branda arkaya dürülür, kum tozu kalkar. Çocuk "Kum açıldı!" deyip havuza koşar (yeni 20 sn ağır çekim).
2. **Kovayı kumun içine koy.** Kova kulübenin önünde (köpeğin su kovası sanılır). Kova kumdayken çocuk havuza varır, kale kurar. Başarı.

## Gizli çözüm (yıldız)
Kulübenin solundaki **plaj topunu** çocuğa ver: kürek unutulur, çimde top peşinde koşar (iki adımda da geçerli).

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Kovayı kapalı brandanın üstüne koymak | Kum altta kalır; kovayı kapar, tarha koşar (varınca; kova alınırsa düzelir) | `sv26.kaza.ortuKova` |
| Kovayı çocuğa vermek | Kovayı çiçek toprağıyla doldurur, tarhta çamurdan kale (hemen) | `sv26.kaza.kovaTarh` |
| Kovayı tarha koymak | Aynı (varınca) | `sv26.kaza.kovaTarh` |
| Branda açık ama kova yok / geç kalmak | Kumu kürekle tarha taşır, papatyalar kuma gömülür | `sv26.kaza.kovaYok` |
| Hiçbir şey | Tarh kazı alanı, papatyalar havada | `sv26.kaza.tarhKazdi` |

## Keşif / bulmaca katmanı
- Branda kapalıyken havuzun "kum" yuvası kapalıdır (ne ipucu ne bırakma): kova brandanın üstünde kalır, ayrı yer sayılır (`ortuUstu`).
- Brandanın ortasında kalenin tümseği görünür: altında bir şey var.
- Köşelerde rüzgâr taşları; açılınca çimene alınmış görünür.
- Süs: bank, çamaşır ipi.

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `kaz` (0,8 hız; ağır çekim 20 sn / 2,5 m) | tarh → varınca `tarhKazdi` | ortu `acik` → `kum`; kova→ortuUstu → `ortuKova`; kova→cocuk → `kovaTarh` (hemen); kova→tarh → `kovaTarh`; top→cocuk → başarı (gizli, alır) |
| `kum` (koşar; ağır çekim 20 sn / 2,5 m) | kum → varınca `kovaYok` | kova→kum → `kale`; kova→cocuk (hemen) / tarh → `kovaTarh`; top→cocuk → başarı (gizli) |
| `kale` (koşar) | kum → başarı | — |

İpuçları: `kaz` → branda (dokun); `kum` → kova → kum. Plan yazıları: `sv26.plan.kum`, `sv26.plan.kale`.
Kova branda açılırken plan değişiminde (1 sn) kuma konursa hafıza sayar (kova→kum `kale`).

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| ortu (DokunEsya, tek sefer) | kum havuzunun üstü | dokun → açık |
| kova (`Oyuncak/B4_Kova`) | kulübenin önü (-1,3; 1,55) | kum |
| top | kulübenin solu | cocuk (gizli) |
| çocuğun elinde | `Esya/B4_ElKuregi` (görsel) | — |

## Yerleşim
Kum havuzu + branda (0,75; -1,65), tarh yuvası (1,4; 0,13; 2,25), kova (-1,3; 1,55), top (-2,2; 0,95), bank (2,15; 1,05; 90°),
çamaşır ipi (2,2; -0,85), `Esya/B4_Bahce`. Çocuk (-1,55; -0,9), 43°.

## Çalışma zamanı
- `B4_KumOrtusu`: başta havuzun kum yuvasını kapatır; açılınca açar, kum tozu, sürtme sesi, hafif sarsıntı.
- `B4_Bahce`: odadaki BahceSuyu'nu kapatır (çamurlu ayak yok), kapı izleyicisi.

## Riskler
- Brandanın üstüne konan eşya, açılınca kuma düşer ama "kum"a konmuş sayılmaz (yeniden bırakılmalı).
- Kale tümseği ve taşlar çarpışmasız süs: brandanın üstündeki eşya taşa hafif girebilir.
