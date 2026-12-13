# Sv12: Mutfak, "Deterjan Dolabı"

- **Yer:** Dünya 1 · Bölüm 2 "Öğle Telaşı", 12. seviye. **Tür:** Zincirleme (iki plan). **Zorluk:** 4.
- **Fiil:** F2 tersi + kilit (tehlikeyi kilitli yere koy, kapat).
- **Kod:** `SahneKurucu.Dunya1_B2.cs` (`Sv12`, `B2TemizlikDolabiKur`, `B2TozDeterjanKur`, `B2DeterjanKur`). Yeni modeller `Mobilya/B2_TemizlikDolabi`, `Esya/B2_TozDeterjan`, `Esya/B2_Deterjan`; yeni simge `b2Deterjan`.
- **Görev:** "Temizlik dolabı açık kalmış: çocuk iksir yapacak!" **Bitiş:** "Dolap kilitli, iksir dükkânı kapandı!" **Kamera:** MUTFAK · KAM 3.

## Plandan küçük değişiklik (gerekçe)
Planda "açık dolaptaki deterjanı kilitli çekmeceye koy, kapat" yazıyor. Mutfakta kilitli çekmece (Sv9) mıknatıs anahtarı ister; bu, seviyeyi Sv9'un tekrarına çevirip zorluğu 5'e çıkarırdı. Onun yerine **çocuk kilitli temizlik dolabı** kullanıldı (KapakliDolap ölçüsünde, kapağında beyaz mandal): "kilitli yer" fikri aynı, ek bir anahtar avı yok. Kural tersine çevrilmiş haliyle korunur: tehlike açıkta, kapat ve kilide güven. Zorluk 4 kalır çünkü ikinci plan (yeşil şişe) ve "iki işi tek hamlede" inceliği var.

## Güdü
Temizlik dolabı açık unutulmuş (bölüm başında kapak açık). Çocuk içindeki şişelerle "iksir" yapmaya gidiyor.

## Kural
Dolabın kapağı kapanınca çocuk kilidi tık eder: çocuk açamaz (`temizlikKapali` = güvenli yer). Tezgâhta bir de yeşil bulaşık deterjanı var; etiketinde kırmızı elma: çocuğun gözünde **elma suyu**.

## Doğru çözüm
1. Kapağı kapat (`Dokunuldu temizlikDolabi → kapali`). Plan: "Dolap kapandı: şimdi tezgâhtaki "elma suyuna" gidiyor!"
2. Yeşil şişeyi buzdolabının üstüne / duvar rafına kaldır **ya da** kapağı açıp içine koy, kapat (`temizlikKapali`) → **başarı**.

**En temiz yol (aha):** daha baştan, kapak açıkken yeşil şişeyi dolaba koy, sonra kapat. Kapanış anı iki işi birden yapar (`Konuldu deterjan → temizlikKapali` hafızada; ikinci plana girer girmez başarı).

Kapak 2. planda yeniden açılırsa çocuk dolaba geri döner (kaza değil, plan "iksir"e döner).

## Gizli çözüm (yıldız)
Masadaki emaye **tencereyi** çocuğa ver: tencere + tahta kaşık + su = zararsız "iksir kazanı" (`alir`, `gizli`).

## Yanlış hamleler

| Hamle | Kaza | Not |
|---|---|---|
| Yeşil şişeyi alçağa (tezgâh, dolap üstü, masa, yer, ocak) | `deterjanAlcak` | ertelenir |
| Yeşil şişeyi çocuğa vermek | `deterjanCocuk` | hemen |
| Toz deterjanı alçağa / çocuğa | `toz` | 1. planda ertelenir, 2. planda hemen |
| Tencereyi ocağa koymak | `tencere` | ertelenir |
| Hiçbir şey yapmamak | `iksir` / `elmaSuyu` | ağır çekim biter |

Mantıklı ama eksik: toz deterjanı dolaptan çıkarıp yükseğe kaldırmak. Çocuk yine açık dolaba gider (raftaki sprey ve şişeler orada): kapak kapanmadıkça iş bitmez.

## Kazalar
- `iksir`: Dolaptaki şişeleri karıştırdı: "İksir hazır!" Mutfak köpük bulutuna döndü!
- `elmaSuyu`: Elma suyu sandı, kapağını açtı: fokur fokur köpük, mutfak baloncuk dolu! (şişe patlar, yeşilimsi köpük)
- `deterjanAlcak`: Yeşil şişe tam boyunda: kaptı, sıktı, masaya köpükten dağ kurdu!
- `deterjanCocuk`: Şişeyi eline verdin: fışş! Çocuk yürüyen baloncuk makinesi oldu!
- `toz`: Toz deterjanı serpti: mutfakta kar yağdı, yerde kardan melek! (kutu patlar, beyaz toz)
- `tencere`: Tencere ocakta: "İksir kaynatıyorum!" Düğmeye uzandı, anne koşarak geldi!

## İpucu
1. plan (iki adım): yeşil şişe → dolabın içi ("Tezgâhtaki yeşil şişeyi de temizlik dolabına koy."), sonra dolap parlar ("Şimdi dolabın kapağını kapat: çocuk kilidi tık!").
2. plan: yeşil şişe → buzdolabı üstü ("Yeşil şişe elma suyu değil: buzdolabının üstüne kaldır.").

## Ağır çekim
İki planda da `agirCekim = 20`, `agirCekimMesafe = 2,5`.

## Yerleşim (Mutfak, ortak yerleşim)
Ortak mutfak (`MtfOrtakYerlesim("MtfTezgahCekmeceli")`); kapaklı dolabın yerinde temizlik dolabı (-0,1; 2,03), üstünde duvar rafı (rafA1/rafA2). Dolabın tabanında toz deterjan; arka tezgâhta lavabonun solunda yeşil şişe; masada tencere ve elma; yerde küp. Çocuk (0,8; -1,5)'ten dolaba bakar.

## Yeni modeller
- **B2_TemizlikDolabi** (70 x 95 x 42 cm): mutfağın adaçayı yeşili; ortada raf, rafta sabit süs eşyalar (arduvaz mavisi sprey, sarı-yeşil sünger, kiremit şişe). Menteşe **sağda**: açık kapak kameradan uzağa döner, iç görünür. Kapakta beyaz çocuk kilidi mandalı. Bölüm başında açık (`Acilir.acik = true`). Kapanınca içindekiler `temizlikKapali`; iç yuva `temizlikIci`; üstü `dolap` (alçak).
- **B2_TozDeterjan** (15 x 20 x 7,5 cm karton): turuncu kutu, arduvaz bant, beyaz bulut etiketi, plastik tutamak; patlayınca beyaz toz.
- **B2_Deterjan** (26 cm): zeytin yeşili şişe, krem etiketinde kırmızı elma, krem kapak ve akıtma ucu; patlayınca yeşilimsi köpük.

## Altı eksen
- **Core Gameplay:** ilk kapanış hamlesi tek başına yetmez (ikinci tehlike çıkar); dikkatli oyuncu iki işi tek hamlede bitirir.
- **Game Feel:** kapak kapanınca küçük sarsıntı (Acilir), kazalarda köpük/toz patlaması.
- **Level Design:** dolap ve yeşil şişe arka duvarda yan yana: göz ikisini birlikte görür; buzdolabı ve raf yakın "güvenli yer".
- **Game UX:** balonda deterjan simgesi; iki adımlı ipucu; plan yazısı "elma suyu"nu adıyla söyler.
- **Audio Design:** kapak sesi dolabın yerinden 3B (Acilir).
- **Polish:** kapağı yeniden açmak kaza değil plan dönüşü; bekleyen kaza eşya geri alınınca düşer.

## Test edilecekler
- Açık başlayan kapak kameradan uzağa (sağa) mı açık? İçerisi görünüyor mu?
- Yeşil şişe dolaba konup kapatılınca ikinci plan anında başarıya geçiyor mu?
