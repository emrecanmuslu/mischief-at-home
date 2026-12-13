# Seviye 7 — Bahçe: "Çamur Banyosu"

**Oda:** Bahçe (ilk dış mekân; yeni oda prefabı `Oda/Bahce`) · **Tür:** Sıralı · **Zorluk:** orta, 2 adım · **Tarih:** 2026-12-13

## Yaramazlık
Çocuk bahçedeki çamur birikintisinde oynamış; ayakları ve dizleri çamur topaklarıyla kaplı. Şimdi eve, holdeki halıya
gidiyor. Kapı ardına kadar açık, halı içeriden görünüyor. Kapıya 2,5 m kala **20 sn ağır çekim** başlar.

## Kural (oyuncunun çıkaracağı mantık)
- Çamurlu ayak halıyı kirletir. Çamur **su** ile akar; paspas çamuru temizlemez.
- Islak ayak da halıyı ıslatır. Islak ayak **paspasta** kurur.
- Yani sıra şöyle: önce su, sonra paspas.

## Doğru çözüm (2 adım)
1. **Musluğu aç.** Musluğun kolu sökülmüş (çocuk açmasın diye), musluk dokununca takırdıyor. Kol, pencere denizliğindeki
   sol saksının altında saklı ("anahtar saksının altında" kalıbı). Saksıyı kaldır, kolu musluğun milindeki halkaya tak.
   Kilit kolu çeyrek tur çevirir, musluk açılır, fıskiye dönmeye başlar.
   Çocuk suya koşar, zıplar, kıkırdar; 3,2 sn içinde çamuru akar → "ıslak" durum.
2. **Paspası kapının önüne koy.** Paspas banktaki yerinde kuruyor. Islak çocuk eve koşar (yine 20 sn ağır çekim).
   Paspas kapının önüne (ya da çocuğun ayağının dibine) konunca çocuk paspasa basar, ayağını siler. Başarı.

## Gizli çözüm (yıldız)
Çamaşır sepetindeki katlı **havluyu** ıslak çocuğa ver (su oyunu sırasında ya da eve koşarken). Çocuk havluyu alır, kurulanır. Başarı.

## Yanlış ama mantıklı hamleler (komik kaza)
| Hamle | Ne olur | Anahtar |
|---|---|---|
| Paspası suyu açmadan kapıya koymak | Yeni paspası gören çamurlu çocuk üstüne atlar, paspas kızak olur, halıya kayar (hemen) | `kaza.bahce.kizak` |
| Paspası çamurlu çocuğun ayağına koymak | Aynı kızak kazası (hemen) | `kaza.bahce.kizak` |
| Çamurlu çocuğa havlu vermek | Havlu çamur rengi olur, ayaklar hâlâ çamurlu (hemen) | `kaza.bahce.havluCamur` |
| Kapıyı kapatmak (çamurlu iken) | Kapı kolu tam boyunda (1 m): açar, çamurla içeri dalar | `kaza.bahce.kapiCamur` |
| Kapıyı kapatmak (ıslak iken) | Aynı, bu kez sırılsıklam | `kaza.bahce.kapiIslak` |
| Hiçbir şey / geç kalmak (çamurlu) | Halı benek benek | `kaza.bahce.camurHali` |
| Paspası koymamak (ıslak) | Halıda küçük göl | `kaza.bahce.islakHali` |

## Keşif / bulmaca katmanı
- Musluk kolsuz: dokununca takırdar, milin üstündeki halka "buraya bir şey takılır" der.
- Denizlik 1,35 m yüksekte: çocuk yetişemez, mantıklı saklama yeri. İki saksıdan yalnız solun altında kol var; sağ saksı boş, oyalar.
- Hortum musluktan fıskiyeye çimde kıvrılarak gider: musluk ile fıskiye arasındaki bağı gösterir.
- Paspas göz önünde (bankta) ama erken kullanılırsa kaza: sırayı düşündürür.
- Süs ve oyalayıcılar: kum havuzu (kova, kürek), plaj topu (çocuğun yolunda, tekmelenir), çamaşır ipi, köpek kulübesi + mama kabı, çiçek tarhı.

## Durumlar
| Durum | Hedef | Geçişler |
|---|---|---|
| `eve` (çamurlu; 0,75 hız; ağır çekim 20 sn / 2,5 m) | kapi → varınca `camurHali` | musluk `acik` → `su`; paspas→kapiOnu/cocuk → `kizak` (hemen); havlu→cocuk → `havluCamur` (hemen); kapi `kapali` → `kapiCamur` |
| `su` (koşar, bekler) | fiskiye | fiskiye `oynadi` → `islak`; havlu→cocuk → başarı (gizli, alır); kapi `kapali` → `kapiIslak` |
| `islak` (koşar; ağır çekim 20 sn / 2,5 m) | kapi → varınca `islakHali` | paspas→kapiOnu/cocuk → `silin`; havlu→cocuk → başarı (gizli); kapi `kapali` → `kapiIslak` |
| `silin` | paspas → başarı | — |

İpuçları: `eve` → saksi1 → muslukYeri; `su` / `islak` → paspas → kapiOnu.
Paspas `islak` başlamadan önce kapı önündeyse yerleşim `eve` durumunda kazadır (yanlış sıra); bu yüzden "önceden koyup bekleme" yolu yok.

## Eşya × yer
| Eşya (kimlik) | Başlangıç | Doğru yer |
|---|---|---|
| muslukKolu | denizlik, saksi1 altında | muslukYeri (duvar yuvası, kalıcı; Kilit) |
| saksi1 / saksi2 (`saksi`, kırılgan) | denizlik | denizlik ya da yer (düşerse kırılır) |
| paspas | bank üstü | kapiOnu (nokta yuva, kalıcı) ya da cocuk |
| havlu | çamaşır sepeti üstü | cocuk (gizli) |
| top, kova, kürek | yol / kum havuzu | serbest (çözümü değiştirmez) |

## Yerleşim (5 x 5 m, kamera köşede (-2,3; 2,5; -2,3))
- +z kenarı: evin arka cephesi (taş temel, kireç sıva, kiremit çatı, oluk). Kapı x -0,9 (açık, içe), alt pencere x 1,35 (kepenkli, denizlikli),
  iki üst pencere, aplik. İçeride kısa hol: parke, oval halı (`evHalisi`), ayakkabılar, askıda mont.
- +x kenarı: sivri uçlu tahta çit. Sol ve ön (kameranın arkası): çalı.
- Dört yanda 10 m yüksek pastel manzara (`Bahce_Arka.png`, `Araclar/Sus/bahce_ciz.py`): gökyüzü, tepeler, kavaklar, komşu evler.
- Çamur birikintisi (-1,3; -1,2): organik dalgalı kenarlı kabarık leke (disk değil), sulu parlak orta, topaklar, sıçramalar.

## Çalışma zamanı: `BahceSuyu` (Assets/_Oyun/Kod/Dunya/BahceSuyu.cs)
Update yok, seyrek döngüler var:
- Başta çocuğun ayak ve diz kemiklerine çamur topakları takar.
- `musluk → acik` olunca fıskiye görünür, döner ve su saçar. Çocuk fıskiyenin 0,95 m yakınında durdukça 0,6 sn'de zıplar,
  1,8 sn'de kıkırdar, 3,2 sn'de çamuru akar (`fiskiye → oynadi`).
- Islakken çocuktan su damlar; paspasa basınca damlama biter.
- `kapi → kapali` olunca çocuk kapıya 0,85 m yaklaştığında kapıyı kendisi açar.

## Riskler / test edilecekler
- Su sesi yok: `Ses.Tur.Sur` alçak perdeyle kullanılıyor. İleride ayrı bir su/fıskiye sesi eklenebilir.
- Kapı boşluğundan geçen yol haritası (0,9 m) ve hol duvarları: çocuk halıya ulaşabiliyor mu?
- Zıpla/Kıkır animasyonları ile bölüm yöneticisinin `Bekle` durumu çakışıyor mu? `Kikir` → `Dur()`.
- 20 sn yeterli mi? İlk denemede kolu bulup takmak gerekiyor; ağır çekim yalnız kapıya 2,5 m kalınca başlıyor, çocuk 0,75 hızla yürüyor.
- Çok sayıda Kutu3B parçası var (çit, kiremit, çiçek). Gerekirse statik birleştirme yapılabilir.
