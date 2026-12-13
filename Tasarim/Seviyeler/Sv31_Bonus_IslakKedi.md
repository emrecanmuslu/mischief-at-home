# Sv31R — Banyo: "Bonus: Islak Kedi"

**Oda:** Banyo (Seviye 6 düzeni) · **Tür:** Sıralı (bonus: birden çok doğru) · **Zorluk:** 4 · **Fikir:** çoklu doğru · **Tarih:** 2026-12-14

## Yaramazlık
Kedi banyonun ortasında, lavabonun önünde oturuyor. Çocuk onu küvette yıkayacak. Yavaş yavaş sokulur (0,6 hız);
kediye 1,2 m kala **20 sn ağır çekim**.

## Kural
- Çocuğun aklı "banyo oyunu"nda: ona başka bir banyo oyunu ya da kediyle başka bir oyun ver.
- Kedi yumağın peşinden koşar; yumak yere düşerse kedi oyuna dalar ve **yakalanır**.

## Doğru yollar (biri yeter)
1. **Raftaki lastik ördeği küvete at** → çocuk ördekle oynamaya koşar (ana yol, ipucu bunu gösterir).
2. **Ördeği çocuğa ver** → ördeği alır, "yıkar".
3. **Sepetteki yumağı çocuğa ver** → kedi yumağa koşar, çocukla oynar (kedi kaçmaz, yıkanmaz).
4. **Gizli:** aynalı dolaptaki baloncuk şişesine paspasın altındaki çubuğu tak, şişeye dokun → baloncuklar uçar, çocuk peşinden koşar.

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Yumağı yere / alçağa / sepete / klozete atmak | Kedi yumağa dalar, yakalanır, küvete (hemen) | `sv31.kaza.yakalandi` |
| Yumağı küvete atmak | Kedi peşinden küvete: sırılsıklam (hemen) | `sv31.kaza.islakKedi` |
| Sabunu çocuğa vermek | Kedi köpük bulutu olur (hemen) | `sv31.kaza.kopukKedi` |
| Çubuksuz şişeyi çocuğa vermek | Baloncuk suyunu kediye boşaltır, şişe gider (hemen) | `sv31.kaza.siseKedi` |
| Hiçbir şey | Kedi küvette, banyo sırılsıklam | `sv31.kaza.kediBanyo` |

## Keşif / bulmaca katmanı
- Ördek raf üstünde (1,55 m), çocuk yetişemez: oyuncu indirmeli.
- Seviye 6'yı oynayan oyuncu baloncuk düzeneğini hatırlar (gizli yıldız).
- Yumak "kedi oyuncağı" olarak bilinir ama burada yere atmak tuzak: kediyi yakalanır kılar.

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `kedi` (0,6 hız; ağır çekim 20 sn / 1,2 m) | kedi → varınca `kediBanyo` | ordek→kuvet → `ordek`; ordek→cocuk / yumak→cocuk → başarı (alır); baloncuk `ufuruldu` → `kovala` (gizli); yumak→yer/alcak/sepet/klozet → `yakalandi` (hemen); yumak→kuvet → `islakKedi` (hemen); sabun→cocuk → `kopukKedi` (hemen); sise→cocuk → `siseKedi` (hemen) |
| `ordek` (koşar) | ordek → başarı | — |
| `kovala` (koşar) | baloncuk → başarı | — |

İpucu: ordek → kuvet. Planlar: `sv31.plan.ordek`, `sv31.plan.baloncuk`.

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| ordek | banyo rafı (1,35; 1,567; 0,85) | kuvet / cocuk |
| yumak | çamaşır sepetinin üstü | cocuk |
| sise + cubuk → baloncuk | aynalı dolap / paspasın altı | siseAgzi, sonra dokun (gizli) |
| sabun | tezgâh | — (yanlış) |

## Yerleşim
Seviye 6 mobilyası (ışık düğmesi ve tıraş köpüğü yok), ördek rafta, yumak sepette, kedi (-0,35; 0,01; 0,35; 90°, oturuyor).
Çocuk kapıdan girmiş (0,9; -0,7), 310°.

## Çalışma zamanı
Yeni bileşen yok: Hayvan (yumak kovalama), BaloncukSisesi, ortak kaza efekti (kedi kabarır).

## Riskler
- "Bonus: süresiz, x/3 sayaç" motor iyileştirmesi (plan madde 6) henüz yok: bonus burada uzun ağır çekimle yumuşatıldı.
- Seviye denetimi `baloncuk` kimliğini prefablarda bulamaz (Seviye 6 ile aynı yanlış alarm).
