# Sv28 — Bahçe: "Hortum Saldırısı"

**Oda:** Bahçe · **Tür:** Sıralı · **Zorluk:** 6 (sıra önemli) · **Fikir:** F10 tersi (aç değil, kapat ve sakla) · **Tarih:** 2026-12-14

## Yaramazlık
Musluk açık; çocuğun elinde hortum tabancası, su fışkırıyor. Kapı ardına kadar açık: holü sulayacak. Kapıya 1,8 m kala **20 sn ağır çekim**.

## Kural
- Suyu kesmek için musluğa dokunulur. Ama musluk çocuğun boyunda (0,55 m): kesilince gidip yeniden açar.
- Kolu sökersen musluk çevrilemez. **Sıra önemli:** su açıkken kol sökülürse musluk açık kalır, bir daha kapanmaz.
- Kol çocuğun yetişemeyeceği yere (denizlik, 1,35 m) saklanmalı.

## Doğru çözüm (2 adım)
1. **Musluğa dokun** → su kesilir. Çocuk "Su kesildi!" deyip musluğu açmaya gider (yeni 20 sn ağır çekim).
2. **Musluğun kolunu sök ve denizliğe (ya da yükseğe) sakla.** Kol sökülünce çocuk kolu aramaya başlar (kol nereye giderse oraya yönelir);
   kol denizliğe konunca başarı.

## Gizli çözüm (yıldız)
Kum havuzundaki **kovayı** çocuğa ver: suyu kovaya doldurup bahçede oynar, ev unutulur (her adımda geçerli).

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Su açıkken kolu sökmek (plandaki gibi ama ters sıra) | Kol elde, musluk kapanmaz; hortumla içeri (hemen) | `sv28.kaza.kolsuzSu` |
| Kapıyı kapatmak | Kapı kolu tam boyunda (Seviye 7 kuralı): açar, içeri dalar | `sv28.kaza.kapiSu` |
| Suyu kesip kolu yerinde bırakmak / geç kalmak | Musluğu yeniden açar | `sv28.kaza.yenidenActi` |
| Kolu yere, alçağa bırakmak ya da musluğa geri takmak | Kolu bulur, takar, açar | `sv28.kaza.kolBuldu` |
| Kolu çocuğa vermek | Aynı (hemen) | `sv28.kaza.kolBuldu` |
| Hiçbir şey | Hol yağmur ormanı | `sv28.kaza.holYagmur` |

**Plandan sapma (gerekçe):** Dunya1_Plani "kapıyı kapat" diyordu; Seviye 7'de kapı kolunun çocuğun boyunda olduğu öğretildi ve kapıyı
kapatmak kaza. Kural tutarlılığı için burada da kapı bir **tuzak**; doğru yol "suyu kes + kolu sakla". Sıra tuzağı (önce kol) eklendi.

## Keşif / bulmaca katmanı
- Seviye 7'de kol takılarak su açılmıştı: tersini düşünmek gerekir (sök).
- Musluk dokununca açılıp kapanır; kolsuzken yalnız sallanır (görsel geri bildirim).
- Denizlik Seviye 7'den bilinen "yüksek saklama yeri".

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `sula` (0,7 hız; ağır çekim 20 sn / 1,8 m) | kapi → varınca `holYagmur` | musluk `kapali` → `musluk`; muslukKolu **alındı** → `kolsuzSu` (hemen); kapi `kapali` → `kapiSu`; kova→cocuk → başarı (gizli, alır) |
| `musluk` (0,9 hız; ağır çekim 20 sn / 2,5 m) | musluk → varınca `yenidenActi` | muslukKolu alındı → `kol`; muslukKolu→denizlik/yuksek → başarı; muslukKolu→başka yer → `kol`; musluk `acik` → `sula`; kapi `kapali` → `kapiSu`; kova→cocuk (gizli) |
| `kol` (koşar; ağır çekim 20 sn / 2,5 m) | muslukKolu → varınca `kolBuldu` | muslukKolu→denizlik/yuksek → başarı; muslukKolu→cocuk → `kolBuldu` (hemen); kapi `kapali` → `kapiSu`; kova→cocuk (gizli) |

İpuçları: `sula` → musluk (dokun); `musluk`/`kol` → muslukKolu → denizlik.

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| musluk (DokunEsya + Kilit) | açık, kol takılı | dokun → kapalı |
| muslukKolu | musluğun milinde (kinematik) | denizlik / yuksek |
| kova | kum havuzu | cocuk (gizli) |
| çocuğun elinde | `Esya/B4_HortumTabancasi` (görsel) | — |

## Yerleşim
Musluk kolu (0,15; 0,705; 2,38) → `Esya/B4_BahceHortum` (koldan sonra), kum havuzu + kova, bank + paspas, çamaşır ipi.
Çocuk fıskiyenin yerinde, hortumun ucunda (0,6; 0,55), 324° (kapıya bakar).

## Çalışma zamanı (`B4_Bahce`, suAcikBaslar + elFiskiyesi)
- Odadaki BahceSuyu kapalı; fıskiye gizli (hortum çocuğun elinde).
- Başta: kilit açık, musluk açık (tek sefer değil: aç/kapa), kol milde kinematik. Su açıkken tabancanın ağzından 0,16 sn'de bir damla ve yerde sıçrama.
- Kol alınınca kilit kapanır; su açıksa musluk "bitti" sayılır (dokununca yalnız sallanır, kapanmaz).
- Kapı kapatılırsa çocuk yanına gelince açar.

## Riskler
- Kol başlangıç yerine 0,3 m'den yakın bırakılırsa olay yayınlanmaz (SurukleEsya "yerinde" kuralı); kol milde kalır, çocuk varınca açar (`kolBuldu`/`yenidenActi`) — anlamca doğru.
- Hortum odada fıskiyeye bağlı kalır; çocuk yürüyünce elindeki tabancayla bağı görünmez (stilize kabul).
