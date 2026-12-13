# Sv30R — Bahçe: "Ters Gün: Çiçek Sulama"

**Oda:** Bahçe · **Tür:** Sıralı (Ters Gün: yeşil balon + kalp) · **Zorluk:** 4 · **Fikir:** F10 (aç) + F4 (aracı hazırla, ver) · **Tarih:** 2026-12-14

## Yaramazlık (tersine)
Bugün çocuk iyilik yapmak istiyor: çiçekleri sulayacak. Ama musluğun kolu yok, elinde kap yok. Yardım etmezsen kendi yöntemleriyle
"sular" (komik kaza). Musluğa 2,5 m kala **20 sn ağır çekim** (yardım süresi).

## Kural
- Su musluktan fıskiyeye gelir (Seviye 7). Kol takılınca musluk açılır, fıskiye döner.
- Dönen fıskiyenin yanına konan kap dolar. Dolu sulama kabı doğru araç; oyuncak kova sel yapar.

## Doğru çözüm (3 hamle)
1. **Kolu musluğa tak.** Kol, çamaşır sepetindeki katlı havlunun altında. Kilit çevirir, su açılır, fıskiye döner.
   Çocuk "Su geldi! Bir kap lazım." deyip fıskiyeye yönelir (yeni 20 sn ağır çekim).
2. **Sulama kabını fıskiyenin yanına (dolum yeri) koy.** Kap kulübenin önünde. 1,6 sn içinde dolar: damlalar, su yüzeyi yükselir, ışıltı.
3. **Dolan kabı çocuğa ver.** Çocuk kabı alır, çiçekleri sulamaya hazır. Başarı.

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Kolu çocuğa vermek | Takar, sonuna kadar çevirir: fıskiye çılgına döner (hemen) | `sv30.kaza.kolCocukta` |
| Dolu oyuncak kovayı vermek | Koca kovayı tek papatyaya boşaltır (hemen) | `sv30.kaza.kovaSel` |
| Boş kabı vermek | Çocuk istemez, geri atar (öğretici ret) | — |
| Kolu bulmamak / geç kalmak | Çamur birikintisinden avuç avuç "su" taşır | `sv30.kaza.camurSulama` |
| Kap bulmamak | Fıskiyeyi tarhın ortasına sürükler | `sv30.kaza.fiskiyeTarh` |

## Keşif / bulmaca katmanı
- Kol havlunun altında: Seviye 7'deki "saksının altı" kalıbının çeşitlemesi.
- Dolum yeri ipucunda sarı halkayla parlar; kova da dolar (yanlış araç dolabilir: düşündürür).

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `musluk` (ağır çekim 20 sn / 2,5 m) | musluk → varınca `camurSulama` | musluk `acik` → `doldur`; muslukKolu→cocuk → `kolCocukta` (hemen) |
| `doldur` (ağır çekim 20 sn / 2,5 m) | fiskiye → varınca `fiskiyeTarh` | doluKap→cocuk → başarı (alır); doluKova→cocuk → `kovaSel` (hemen) |

İpucu adımları: `musluk` → muslukKolu → muslukYeri; `doldur` → sulamaKabi → dolumYeri, sonra doluKap → cocuk.
Musluk açıkken kap önceden dolum yerine konduysa hemen dolar (hafıza: adım 1 tamam sayılır).

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| muslukKolu | sepet üstü, havlunun altı | muslukYeri (Kilit) |
| havlu | sepet üstü | — (kaldırılır) |
| sulamaKabi → doluKap (`Oyuncak/B4_SulamaKabi`) | kulübenin önü (-1,4; 1,35) | dolumYeri, sonra cocuk |
| kova → doluKova (`Oyuncak/B4_Kova`) | kum havuzu | — (yanlış) |

## Yerleşim
Sepet (1,6; -0,45; -15°) + kol + havlu, sulama kabı, kum havuzu + kova, tarh yuvası, `Esya/B4_DolumYeri` (0,92; 0; 0,6), bank, `Esya/B4_Bahce`.
Çocuk (-1,4; -1,3), 22°.

## Çalışma zamanı
- `B4_Bahce`: musluk açılınca fıskiye döner, su yayları, damla (BahceSuyu kapalı: su oyunu/çamur yok).
- `B4_Dolum`: dolum yerine kap konunca su açıksa 1,6 sn sonra doldurur, kimliği değiştirir (sulamaKabi → doluKap, kova → doluKova).

## Riskler
- Seviye denetimi `doluKap` / `doluKova` kimliklerini prefablarda bulamaz (çalışma zamanında doğar): uyarı yanlış alarm (Sv06'daki `baloncuk` gibi).
