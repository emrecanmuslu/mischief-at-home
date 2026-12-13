# Sv34: Çocuk odası, "Karanlıktan Korkuyor"

- **Tür:** Sıralı. **Zorluk:** Z5. **Fiil:** F17 (ışık), ilk öğretim. **Gece.**
- **Kod:** `SahneKurucu.Dunya1_B5.cs` (`Sv34`).
- **Bileşen:** `Dunya/Seviye/B5_FenerIsigi.cs` (fenerin gerçek spot ışığı). Prefab: `Esya/B5_Fener` (Sv8Fener kopyası + ışık + ay kapağı yuvası).

## Güdü
Oda karanlık, çocuk korkuyor. Parmak uçlarında (yavaş) kapıya gidiyor: anne-babasının yatağına kaçacak, kimse uyuyamayacak.

## Çözüm
1. Pencere yanındaki çekmeceli dolabın orta çekmecesinde pil var.
2. Pili yatak yastığının altındaki fenerin pil yerine (`fenerPil`) tak.
3. Fenere dokun: sıcak huzme yanar ("Dokunuldu fener → calisti"). Çocuk fenere koşar, alır, sarılır: **başarı**.

## Gizli çözüm
Kedi kulesinin alt katındaki ayıcığı çocuğa ver: nöbetçi ayı, korku kaçar.

## Yanlış hamleler

| Hamle | Sonuç | Metin |
|---|---|---|
| Süre dolar | `kapi` | Kapıyı açıp anne-babanın yatağına daldı: babanın horlaması bitti, kimse uyuyamadı! |
| Sönük feneri vermek | erken (şaşırır, devam eder) | – |
| Masa lambasını vermek | `lambaVer` (hemen) | Masa lambasını kucakladı: kablo gerildi, lamba fırladı, çat! |
| Pili vermek | `pilVer` (hemen) | Pili uğur taşı yaptı, sıkı sıkı tuttu, yine de kapıya koştu! |
| Lambayı kırmak | `kirildi` | Çat! Lamba kırıldı, oda daha da karardı. |

## Altı eksen
- **Core Gameplay:** Üç adım (bul, tak, yak); bölümün ışık fiilini güvenle öğretir. Sönük fener "erken" sayılır: ceza yok, ders var.
- **Game Feel:** Fener yanınca huzme yumuşakça açılır (tween), cam renk döngüsüne girer, zerre saçılır. Çocuk koşup sarılır.
- **Level Design:** Pil odanın bir ucunda (dolap), fener öbür ucunda (yastık altı): oyuncu odayı dolaşır. Kapı ön köşede, yol açık.
- **Game UX:** İpucu adımları: pil → fenerPil, sonra "fenere dokun". Kapalı çekmece ipucunda parlar.
- **Audio Design:** Pil takma (kapak sesi), fener tıkı, çocuğun yürüyüşü 3B.
- **Polish:** Fener yastığın altından görünür; masa lambası kırılabilir ("Temiz ev" yıldızı riski).
