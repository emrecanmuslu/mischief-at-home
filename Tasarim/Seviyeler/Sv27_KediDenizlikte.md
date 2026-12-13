# Sv27 — Bahçe: "Kedi Denizlikte"

**Oda:** Bahçe · **Tür:** Sıralı · **Zorluk:** 5 · **Fikir:** F3 (hayvanı oyuncakla yönlendir) · **Tarih:** 2026-12-14

## Yaramazlık
Kedi pencere denizliğinde (1,35 m) güneşleniyor. Çocuk tarhın önündeki büyük boş saksıları üst üste dizip yanına tırmanacak
(kule başlamış: biri ters, üstünde küçük saksı). Saksılara 2,5 m kala **20 sn ağır çekim**.

## Kural
- Kedi yüksekte kaldıkça çocuk tırmanmaya çalışır. Kedi inerse çocuk tırmanmaz, onunla oynar.
- Kedi oyuncağın (yumak) peşinden gider; ama yalnız oyuncak **aşağıdaysa** atlar.

## Doğru çözüm (1 hamle, keşifli)
**Banktaki yumağı yere at** (çim, kum, tarh ya da alçak bir yer). Kedi miyavlar, denizlikten kavisle çimene atlar (toz, ayak sesi),
yumağa koşar, patiyle oynar. Çocuk "Kedi indi!" deyip oyuna koşar. Başarı.

## Gizli çözüm (yıldız)
**Pencerenin üst yarısına dokun**: iki kanat dışarı açılır, içerisi karanlık, perde toplu; kedi döner ve içeri süzülür. Kule bitmeden biter.

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Yumağı çocuğa vermek | Yumağı kediye sallar; kedi tepeden üstüne atlar, ikisi tarha yuvarlanır (hemen, kedi kabarır) | `sv27.kaza.yumakCocuk` |
| Kovayı çocuğa vermek | Kovayı ters çevirip kuleye basamak yapar (hemen) | `sv27.kaza.kovaBasamak` |
| Yumağı denizliğe koymak | Kedi patiyle yoklar, inmez; çocuk tırmanmaya devam (etkisiz) | — |
| Hiçbir şey | Kule sallanır, çocuk tarha oturur | `sv27.kaza.saksiKule` |

## Keşif / bulmaca katmanı
- Kedinin oyuncakla yönlendirilmesi Sv03/Sv04'ten bilinir; yeni olan: yüksekten indirmek için oyuncağın **aşağıda** olması.
- Pencerenin kanatları dokunulabilir ama göze batmaz (gizli yol).
- Kum havuzundaki kova kuleye "basamak" olur: oyalayıcı yanlış.

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `kule` (0,8 hız; ağır çekim 20 sn / 2,5 m) | saksilar → varınca `saksiKule` | yumak→yer/alcak/kum/tarh → `oyna`; yumak→cocuk → `yumakCocuk` (hemen); kova→cocuk → `kovaBasamak` (hemen); pencere `acik` → başarı (gizli) |
| `oyna` (koşar) | kedi → başarı | — |

İpucu: yumak → yer ("Banktaki yumağı yere, çimenin üstüne at"). Plan: `sv27.plan.oyna`.

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| yumak | bank (2,12; 0,5; 1,25) | yer / alcak / kum / tarh |
| kova | kum havuzu | — (yanlış) |
| pencere (DokunEsya) | kapalı | dokun (gizli) |

## Yerleşim
Kedi denizlikte (1,5; 1,356; 2,37; -90°, oturuyor), `Esya/B4_Pencere` (1,35; 1,8; 2,5), `Esya/B4_DenizlikKedisi`,
`Mobilya/B4_BuyukSaksi` (0,75; 1,6; 10°), tarh yuvası, bank, yumak, kum havuzu + kova, çamaşır ipi, `Esya/B4_Bahce`. Çocuk (-1,2; -0,8), 39°.

## Çalışma zamanı
- `B4_DenizlikKedisi`: başta kedinin oyuncak listesini boşaltır (Hayvan'ın yol bulucusu yüksekten inişi bilmez, havada yürürdü);
  yumak aşağı konunca kendi atlayışını yapar (çömelme, zıplama klibi, kavis, konuşta yaylanma + toz + ayak sesi, hafif sarsıntı),
  sonra `Hayvan.Kovala`; listeyi geri verir. Pencere açılınca kedi içeri süzülür ve gizlenir.
- `B4_Bahce`: BahceSuyu kapalı.

## Riskler
- İniş noktası (1,5; 0; 1,7) tarhın önünde, saksıların sağında: başka yerleşimde değişirse `inis` güncellenmeli.
- Kedi pencereden girince kapanır (Etkilesimli kaydı düşer); başarıdan sonra olduğu için sorun yok.
