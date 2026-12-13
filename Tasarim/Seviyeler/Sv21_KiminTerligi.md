# Sv21: Koridor, "Kimin Terliği?"

- **Yer:** Dünya 1 · Bölüm 3 "Misafir Geliyor", 4. seviye (21). **Tür:** Sıralı. **Zorluk:** 5.
- **Fiil:** F11 Ver (doğru eşyayı ver) + ret (yanlış eşyayı fırlatır).
- **Kod:** `SahneKurucu.Dunya1_B3.cs` (`Sv21`, `B3TerlikKur`); yeni modeller `Esya/B3_TerlikKedi`, `Esya/B3_TerlikOrdek`, `Esya/B3_TerlikBaba`; kilit ve askı Sv19'dan. Yeni simge `terlik`.

## Güdü
Yalınayak dışarı (kapı önüne) çıkacak, misafiri karşılamaya.

## Kural
Kendi terliğini giyerse mutlu, içeride kalır. Başkasının terliğini istemez: "benim değil" der, başını sallar, fırlatır (motorun ret davranışı: geçişi olmayan eşya). Büyük/uygunsuz ayakkabı kazadır.

## Doğru çözüm
Duvardaki çocuğun kendi çizdiği **kedi resmine** bak: terliği de kedili. Konsolun üst çekmecesini aç, **kedili terlikleri** çocuğa ver → alır, sarılır: **başarı**.

## Ret (kaza değil)
Kuzeninin **ördekli terliği** (aynı boy, hardal sarısı): çocuk "ıh-ıh" der, rozet çarpı olur, terliği yana fırlatır. Oyuncu doğru terliği aramaya devam eder.

## Gizli çözüm (yıldız)
Kapıyı kilitle (anahtarı kilide tak) → çocuk kilitteki anahtarı çevirmeye yönelir → anahtarı askıya as: **gizli başarı**. Bu adımda kedili terlik de çözer.

## Yanlış hamleler

| Hamle | Sonuç |
|---|---|
| Babanın büyük terliğini vermek | kaza, hemen `babaTerlik` |
| Annenin topuklularını vermek (ayakkabı kutusunda) | kaza, hemen `topuklu` |
| Ördekli terliği vermek | ret (fırlatır), kaza yok |
| Hiçbir şey | `yalinayak` |
| (gizli yolda) anahtarı yere/çocuğa / bekleme | `anahtarYerde` / `anahtarVer` / `kilitActi` |

## Kazalar
- `yalinayak`: Yalınayak kapının önünde: soğuk mermer, "Buz pateni!" diye kaydı.
- `babaTerlik`: Babasının terliklerini giydi: iki adımda kayak yaptı, kapıya kadar kaydı!
- `topuklu`: Annesinin topukluları! Tak tak tak, kapıdan çıkıp merdivende defile.
- `kilitActi`, `anahtarYerde`, `anahtarVer`: Sv19 ile aynı (kapı açılır).

## İpucu
"Duvardaki resme bak: kedili terlikler onun. Konsolun üst çekmecesinde." (kediTerlik → çocuk; çekmece kapalıysa önce çekmece parlar)

## Yerleşim (Koridor)
Konsol: üst çekmecede kedili terlik (0,955; 0,632; 1,75), tepside anahtar. Ördekli terlik koridorda (-0,55; 0; 1,2), babanınki paspasta. Ayakkabılıkta ayakkabı kutusu (topuklular). Kedi resmi arka duvarda (-0,85; 1,5; 2,77). Kilit kapıda, askı sağ duvarda. Çocuk (-0,35; 0; -1,2).

## Yeni modeller
Bir çift terlik = tek eşya (taban, iç taban, kapalı burun bandı).
- **B3_TerlikKedi** (17 cm, zencefil): bantta iki kedi kulağı, gözler, pembe burun. `B3_Giyilir` bileşeni (yalnız Sv24'te etkin).
- **B3_TerlikOrdek** (17 cm, hardal): turuncu gaga, gözler.
- **B3_TerlikBaba** (29 cm, kahverengi): düz bant, dikiş.

## Altı eksen
- **Core Gameplay:** gözlem bulmacası: "kimin?" sorusu sahnedeki resimle cevaplanır; ret yanlışı cezalandırmadan öğretir.
- **Game Feel:** ret rozeti, fırlatma; kazalarda kayma/koşu.
- **Level Design:** ipucu (kedi resmi) kapının yanında, kamera karşısında; doğru terlik kapalı çekmecede.
- **Game UX:** terlik simgesi görevde; balonda kapı; çekmece ipucu.
- **Audio Design:** kilit ve kapı sesleri 3B.
- **Polish:** ördekli terlik tekrar verilebilir (her seferinde ret).

## Uyarlama notu
Plan "pijamasının renginde terliği ver" diyordu. Çocuk modelinin pijama rengi oyunda belirgin değil; okunur bir ipucu için **pijama rengi yerine kedi motifi** (çocuğun kendi kedi resmi ↔ kedili terlik) kullanıldı. Fikir (eşleştirip doğru terliği vermek, yanlışı fırlatır) ve zorluk aynı. Var olan `KrdTerlik` prefabının rengi yerleşimde değiştirilemediği (renk yalnız kökteki Kutu3B'ye uygulanıyor) için üç yeni terlik modeli yapıldı.
