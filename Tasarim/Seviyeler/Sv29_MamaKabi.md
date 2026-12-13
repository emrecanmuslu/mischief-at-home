# Sv29 — Bahçe: "Mama Kabı"

**Oda:** Bahçe · **Tür:** Sıralı · **Zorluk:** 5 · **Fikir:** F13 (doğru yere koy) + F3 (hayvan) · **Tarih:** 2026-12-14

## Yaramazlık
Bankta kedi maması paketi (üstünde balık resmi). Çocuk onu "balıklı kurabiye" sanıyor, yiyecek. Kedi evin dibinde boş kabının yanında
oturmuş bekliyor. Pakete 2,5 m kala **20 sn ağır çekim**.

## Kural
- Mama kedinindir: kedinin kabına konunca kedi yemeye koşar, çocuk da onu izlemeye gider.
- Yükseğe saklamak işe yaramaz: kedi zıplar, paketi devirir.

## Doğru çözüm (1 hamle)
**Mama paketini kedinin kabına koy.** Paket kabın üstünde eğilir, taneler sıçrar (hışırtı), kapta mama belirir, paket kabın yanına yatar.
Kedi kaba koşar, başını eğip yer (arada miyav). Çocuk "Kedi mamasına kavuştu!" deyip izlemeye gider. Başarı.

## Gizli çözüm (yıldız)
Denizlikteki **elmayı** (çocuk yetişemez) indirip çocuğa ver: gerçek atıştırmalık; çocuk elmayı alır.

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Paketi çocuğa vermek | "İlk tadımcı" olur (hemen; kedi kabarır) | `sv29.kaza.mamaCocuk` |
| Paketi denizliğe / yükseğe saklamak | Kedi sıçrar, paketi devirir, mamalar çocuğun önüne yağar (varınca) | `sv29.kaza.kediDevirdi` |
| Paketi yere / alçağa koymak | Çocuk yeni yerine yönelir, sonunda yer | `sv29.kaza.mamaYedi` |
| Hiçbir şey | Paketi açar, çıtır çıtır; kedi bakakalır | `sv29.kaza.mamaYedi` |

## Keşif / bulmaca katmanı
- Kedi boş kabın yanında oturuyor: "bu kabın bir sahibi var" ipucu.
- Kabın üstünde ipucunda sarı halka parlar.
- Elma denizlikte: çocuğun yetişemediği yerde gerçek yiyecek (gizli).

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `mama` (0,8 hız; ağır çekim 20 sn / 2,5 m) | mama → varınca `mamaYedi` | mama→mamaKabi → `izle`; mama→cocuk → `mamaCocuk` (hemen); mama→denizlik/yuksek → `kediDevirdi`; elma→cocuk → başarı (gizli, alır) |
| `izle` | kedi (0,75 m) → başarı | — |

İpucu: mama → mamaKabi. Plan: `sv29.plan.izle`.

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| mama (`Esya/B4_MamaPaketi`) | bank (2,12; 0,445; 1,2; 90°) | mamaKabi (nokta yuva, kalıcı) |
| elma | denizlik (1,75; 1,356; 2,37) | cocuk (gizli) |

## Yerleşim
Bank, mama paketi, `Esya/B4_KediKabi` (0,4; 0; 1,7), kedi (0,82; 0,01; 1,72; -90°, oturuyor), elma, kum havuzu, çamaşır ipi, `Esya/B4_Bahce`.
Çocuk (-1,0; -1,2), 52°.

## Çalışma zamanı (`B4_MamaKabi`)
Paket yuvaya oturunca kilitlenir; kalkar, eğilir (115°), taneler + sürtme sesi, kaptaki mama büyür, paket sallanır, kabın yanına yatar.
Sonra `Hayvan.Kovala(kap)`; kedinin varışı 0,2 sn'de bir yoklanır, varınca 4 kez başını eğer (yeme), bir miyav.

## Riskler
- Kedi kabın hemen yanında başlar: Kovala kısa sürer, yeme hemen başlar (beklenen).
