# Sv02: Salon, "Çizgi Film Saati"

- **Yer:** Dünya 1 · Bölüm 1 "Günaydın", 2. seviye. **Tür:** Sıralı (iki plan + bitiş). **Zorluk:** 1 (öğretim).
- **Fiil:** F2 Dokun + pil (birleştir → dokun). İlk kez öğretilir; tek adım kısa yol.
- **Kod:** `Assets/_Oyun/Kod/Editor/SahneKurucu.Dunya1_B1.cs` (`Sv02`). Yeni model yok; yeni simge `cizgifilm`.

## Güdü
Çocuk komodinin üstündeki masa lambasının abajurunu **şapka** yapmak istiyor. Lamba seramik ayaklı, kırılgan; komodin 0,45 m, eli yetişir.

## Kural
Çocuğun aklı, kendisini daha çok çeken bir şeye kayarsa lambayı unutur. Lamba yukarı kaldırılsa bile "şapka" fikri bitmez: başka lambaya döner.

## Doğru çözüm
1. Masada kumanda ile pil yan yana durur (ilk öğretim: ikisi de açıkta).
2. Pili kumandanın arkasındaki pil yerine bırak (`Konuldu pil → kumandaPil`; pil içine kayar, kumanda zıplar).
3. Kumandaya dokun → TV açılır, ekranda renkler döner (`Dokunuldu kumanda → calisti`).
4. Çocuk "?" der, lambayı bırakıp TV'nin önüne koşar: **başarı** ("Çizgi film başladı: lamba unutuldu!").

Pilsiz dokunuşta kumanda titrer, boş tık çalar (öğretici geri bildirim, ceza yok).

## Mantıklı ama eksik (zincir)
Lambayı rafa, yükseğe ya da kapaklı dolabın içine koyup kapağı kapatmak lambayı kurtarır, ama çocuk **sol köşedeki ayaklı lambaya** yönelir (plan yazısı: "Masa lambası yukarıda: şimdi ayaklı lambaya gidiyor!"), yeni 20 sn ağır çekim. Çözüm yine TV. Böylece "kaldır" (Sv01'in fiili) arka arkaya ana çözüm olmaz.

## Gizli çözüm (yıldız)
TV'nin sağındaki oyuncak **kovayı** çocuğa ver: "Şapkam bu!" diye kucaklar (`alir`). Her iki planda geçerli.

## Yanlış hamleler

| Hamle | Kaza | Not |
|---|---|---|
| Lambayı yere, alçağa, dolap üstüne, komodinin başka yerine, açık dolaba koymak | `alcak` | ertelenir (düzeltilebilir) |
| Lambayı kanepeye koymak | `kanepe` | ertelenir |
| Lambayı çocuğa vermek | `alcak` | hemen |
| Lamba sert düşüp kırılırsa | `kirildi` | |
| Hiçbir şey yapmamak (masa lambası) | `lamba` | ağır çekim biter |
| Hiçbir şey yapmamak (ayaklı lamba) | `ayakli` | |

## Kazalar
- `lamba`: Abajuru kafasına geçirdi: "Şapkam!" Lamba yere, çat!
- `alcak`: Lamba eline yetti: abajur şapka oldu, gövdesi yere uçtu!
- `kanepe`: Lambalı kanepe trambolini: hop hop, lamba uçtu!
- `ayakli`: Ayaklı lambanın abajurunu kafasına taktı: lamba sallandı, devrildi, güm!
- `kirildi`: Çat! Masa lambası paramparça.

## İpucu adımları
1. `pil → kumandaPil`: "Masadaki pili kumandanın arkasına tak."
2. `kumanda` (yalnız parlar): "Kumandaya dokun: çizgi film başlasın!"

## Ağır çekim
Lamba ve ayaklı lamba planlarında `agirCekim = 20`, `agirCekimMesafe = 2,5`. Çocuk başta 3,3 m uzakta: oyuncunun keşfetmeye zamanı var.

## Yerleşim (Salon)
Sağ duvar: raf (1,4 m), komodin + masa lambası (hedef), kapaklı dolap (kapının önü boş). Ön orta: masa (kumanda + pil). Arka duvar: kanepe (biraz sağa alındı, sol köşeye yol kalsın), tablo, TV, kova; sol köşe: ayaklı lamba + görünmez hedef `ayakliLamba` (Sv8Isaret). Yolda bir küp (tekmelenir).

## Plan değişikliği
Plan: "çocuk lambayı bırakıp TV'ye koşar". Lamba yükseğe kaldırılınca hedefin ayaklı lambaya geçmesi eklendi: Sv01'in fiili (kaldır) burada ana çözüm olmasın, yeni fiil (dokun) öne çıksın.

## Altı eksen
- **Core Gameplay:** iki eşyayı birleştir, dokun; kaldırma yalnız erteler. Risk az, ödül anında.
- **Game Feel:** pil kumandaya kayar, kumanda zıplar, TV parlayıp renklenir; çocuk "?" ile döner, koşar.
- **Level Design:** hedef (sağ duvar) ile çözüm (ön masa) ve ödül (arka TV) üç ayrı köşede; çocuğun yolu açık.
- **Game UX:** pilsiz dokunuşta titreme ve boş tık; iki adımlı ipucu; niyet balonunda ampul, sonra TV simgesi.
- **Audio Design:** pil takılınca kapak sesi, dokunuşta tık (3B, kumandadan), TV açılış tıkı (TV'den).
- **Polish:** pil tek kez girer; gizli kova iki planda da geçerli; kırılma ayrı kaza.
