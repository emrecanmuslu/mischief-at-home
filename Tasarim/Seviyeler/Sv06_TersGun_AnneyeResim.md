# Sv06: Koridor, "Ters Gün: Anneye Resim"

- **Yer:** Dünya 1 · Bölüm 1 "Günaydın", 6. seviye (remiks, Ters Gün). **Tür:** Zincirleme (elmas: iki yardım, sıra serbest). **Zorluk:** 2 (nefes).
- **Fiil:** F4 tersi (doğru eşyayı ver, çocuğa yardım et). Sv05 (Ruj) ile aynı koridor ve eşyalar; yeni model yok.
- **Kod:** `SahneKurucu.Dunya1_B1.cs` (`Sv06`). Niyet rengi yeşil (0,36; 0,66; 0,42), simge kalp.

## Güdü
Çocuk anneye sürpriz resim yapmak istiyor. Ne kâğıdı ne kalemi var: kalem diye **annenin çantasındaki ruja** gidiyor.

## Kural
Ters Gün: çocuğu durdurmuyoruz, ona yardım ediyoruz. Resim için iki şey lazım: duvarda kâğıt, elde kalem. Eksik olanı annenin eşyalarıyla ya da duvarla tamamlar.

## Doğru çözüm (sıra serbest)
- Resim defterini (konsolun alt çekmecesi) çizim yerine as → plan "kagitVar": "Kâğıt hazır! Kalem diye annenin çantasına gidiyor."
- Boya kalemlerini (portmantodaki sırt çantası) çocuğa ver → plan "kalemVar": "Kalemler tamam! Ama kâğıt yok: duvara mı çizecek?"
- İkisi tamamlanınca plan "resim": çocuk kâğıda koşar, **resmi gerçekten çizer** (hedef `karalama`: kırmızı güneş, çöp adam ve kalem verildiği için gökkuşağı kâğıtta belirir) → **başarı**: "Anneye kocaman bir resim: sürpriz hazır!"

## Gizli çözüm (yıldız)
Kalemler elindeyken defteri asmak yerine **doğrudan çocuğa ver**: yere uzanıp çizer (`alir`).

## Yanlış hamleler

| Hamle | Durum | Kaza | Not |
|---|---|---|---|
| Annenin çantasını çocuğa vermek | hepsi | `pudra` | hemen |
| Ev anahtarını vermek | hepsi | `anahtar` | hemen |
| Topukluları vermek (Sv05'te gizliydi!) | hepsi | `topuklu` | hemen: yardım değil, oyalama |
| Çantayı yükseğe kaldırmak | basla, kagitVar | `kusmus` | ertelenir: "yardım et" günü engellemek küstürür |
| Hiçbir şey yapmamak | basla | `rujDuvar` | |
| Hiçbir şey yapmamak | kalemVar | `kalemDuvar` | |
| Hiçbir şey yapmamak | kagitVar | `rujKagit` | |

## Kazalar
- `rujDuvar` (Cizim): Çantadan annenin rujunu buldu: duvara anneye kocaman bir güneş!
- `kalemDuvar` (Cizim): Kalem var, kâğıt yok: duvar rengârenk bir sergi oldu!
- `rujKagit` (Cizim): Resim kâğıtta, ama annenin ruju kütük oldu!
- `pudra`: Annenin çantası açıldı: koridor pembe pudra bulutu!
- `anahtar`: Anahtarı kaptı: "Anneye çiçek toplayacağım!" Dış kapıya koştu!
- `topuklu`: Topukluları giydi, tıkır tıkır defile: resim unutuldu!
- `kusmus`: Çanta yukarıda, kalem yok: küstü, kapının önünde tepindi!

## İpucu adımları
- basla: 1) `defter → cizimYeri` "Konsolun alt çekmecesindeki resim defterini duvardaki çizim yerine as." 2) `boyaKalemi → cocuk` "Portmantodaki sırt çantasından boya kalemlerini çıkarıp çocuğa ver."
- kalemVar: yalnız 1. adım; kagitVar: yalnız 2. adım. (Eşya kapalı çekmecede/çantadaysa önce kap parlar.)

## Ağır çekim
basla, kalemVar, kagitVar: `agirCekim = 20`, `agirCekimMesafe = 2,5`. kalemVar'da çocuk duvarın 1 m önünde durur: "resim"de kâğıda koşacak yolu kalsın (Karalama varış süresine göre çizer).

## Plan değişikliği
Plan "defteri as, kalemleri ver; ruj/çanta değil" diyordu. Ruj sürüklenebilir eşya değil (yalnız elde görsel), bu yüzden "ruj" çantanın içinde düşünüldü: çocuğun hedefi çantadır. Sıra serbest bırakıldı (elmas): Ters Gün nefes seviyesi; sıranın önemi Sv05'te öğretildi. Topuklular Sv05'te gizli çözümdü, burada bilinçli olarak yanlış (oyalama yardım değildir).

## Altı eksen
- **Core Gameplay:** iki yardım, iki sıra; her yarım adım çocuğun planını değiştirir, eksik kalan tehlikeyi gösterir.
- **Game Feel:** başarıda çizgiler kâğıtta tek tek belirir, kalem kutusu çocuğun yanına seker, sonra kıkırdar.
- **Level Design:** bilinen koridor; kâğıt (konsol), kalem (portmanto) ve tehlike (çanta, konsol üstü) aynı duvarda sırayla.
- **Game UX:** yeşil balon + kalp her planda: "bu gün yardım günü" okunur; plan yazıları eksik olanı söyler.
- **Audio Design:** çizim sesi duvardan (Karalama, 3B); kazalar mevcut sesler.
- **Polish:** iki yol da aynı "resim" bitişine bağlanır; dünya hafızası ile önceden yapılmış adım sayılır.
