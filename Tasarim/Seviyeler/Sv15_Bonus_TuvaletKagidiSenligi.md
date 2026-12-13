# Sv15R: Banyo, "Bonus: Tuvalet Kâğıdı Şenliği"

- **Yer:** Dünya 1 · Bölüm 2 "Öğle Telaşı", 15. seviye (bonus, nefes). **Tür:** Sıralı (çoklu doğru). **Zorluk:** 3.
- **Fiil:** karışık (F8 sesle çek, F7 birleştir, F1 yerine koy); hepsi önceden öğrenilmiş.
- **Kod:** `SahneKurucu.Dunya1_B2.cs` (`Sv15`). Sv10'un radyosu (`Esya/B2_Radyo`, `B2_Radyo.cs`) yeniden kullanılır; yeni simge `b2Rulo`.
- **Görev:** "Bonus! Tuvalet kâğıdı tehlikede: çocuğu oyala, biri yeter!" **Bitiş:** "Rulolar yerinde, şenlik başka yerde!" **Kamera:** BANYO · KAM 3.

## Güdü
Rezervuardaki rulo. Çocuk onu açıp banyoyu mumya müzesine çevirecek (parmak ucu, ağır çekim).

## Kural
Bonus: üç doğru yol, **biri yeter**. Hepsi her planda geçer.

## Doğru çözümler
1. **Radyo:** lavabodaki radyoya dokun → "Müzik başladı: rulolar unutuldu, dans başladı!" (çocuk radyoya koşar, ritme zıplar).
2. **Baloncuk:** küvet üstündeki raftan baloncuk şişesini al, yerdeki üfleme çubuğunu şişenin ağzına tak; şişeye dokun (üfle) → "Baloncukların peşine düştü!" ya da hazır şişeyi çocuğa ver (`alir`).
3. **Ördek:** çamaşır sepetinin üstündeki lastik ördeği küvete koy → "Ördek küvette: vak vak yüzme yarışı!"

## Gizli çözüm (yıldız)
Klozet kapağındaki katlı **havluyu** çocuğa ver: rulo yerine kendini havluyla mumyalar (`alir`, `gizli`).

## Plan değişimi
Ruloyu yükseğe kaldırmak (aynalı dolap, raf) çözüm değil, plan değiştirir: "Rulo yukarıda: yedekler için lavabo dolabına gidiyor!" (dolapta çocuk kilidi yok, iki yedek rulo var). Üç yol orada da geçer.

## Yanlış hamleler

| Hamle | Kaza | Not |
|---|---|---|
| Ruloyu küvete | `islak` | ertelenir (2. planda hemen) |
| Ruloyu klozet kapağına | `klozet` | ertelenir |
| Ruloyu lavabo dolabına | `lavabo` | çocuk kilidi yok |
| Ruloyu sepete / yere / alçağa / çocuğa | `alcak` | çocuğa verince hemen |
| Yedek ruloları çocuğa vermek | `alcak` | hemen |
| Çubuksuz şişeyi çocuğa vermek | `sise` | hemen |
| Ördeği çocuğa vermek (küvete değil) | `ordekKlozet` | hemen: "yüzme dersi" klozette |
| Hiçbir şey yapmamak | `sargi` / `yedek` | ağır çekim biter |

## Kazalar
- `sargi`: Ruloyu kaptı, koştu: banyo mumya müzesi, kendisi de baş mumya!
- `yedek`: Dolapta yedek ruloları buldu: iki rulo birden, banyoda kâğıt karnavalı!
- `islak`: Rulo küvette ıslandı: kâğıt hamurundan duvara sanat eseri!
- `klozet`: Rulo klozet kapağında: kapak açıldı, rulo suya, sifon gurul gurul!
- `lavabo`: Lavabo dolabında çocuk kilidi yok: rulolar dışarı, şenlik içeri!
- `alcak`: Rulo tam boyunda: ucundan tuttu, koridora kadar uzattı!
- `sise`: Çubuksuz şişeyi başına dikti: baloncuk suyu saçlarda, rulo da peşinden!
- `ordekKlozet`: Ördeğe yüzme dersi verecekti: klozette! Rulo da can simidi oldu.

## İpucu
1. plan: radyo parlar, "Radyoyu aç, ördeği küvete koy ya da baloncuk yap: biri yeter!"
2. plan (dolap): ördek → küvet, "Ördeği küvete koy: çocuk yüzme yarışına dalar!"

## Ağır çekim
Rulo ve dolap planlarında `agirCekim = 20`, `agirCekimMesafe = 2,5`. Üç sevinç planında yok.

## Yerleşim (Banyo, Seviye 6 ile aynı oda)
Rezervuarda rulo; lavabo dolabında iki yedek rulo. Lavabonun sağında radyo (Sv10'daki), küvet üstü rafta baloncuk şişesi, küvetin önünde yerde üfleme çubuğu, çamaşır sepetinin üstünde lastik ördek, klozet kapağında katlı havlu. Çocuk (0,9; -0,7)'den rezervuara bakar. Üç çözüm odanın üç ayrı köşesinde: hangisini görürse onunla çözer.

## Altı eksen
- **Core Gameplay:** üç eşit yol, tek hamleden (radyo) iki hamleye (baloncuk) kadar; gizli yol yaratıcılığı ödüllendirir.
- **Game Feel:** radyo nabzı, baloncuklar, ördek sıçraması; kazalarda kâğıt parçaları.
- **Level Design:** çözümler odaya dağılmış (lavabo, küvet rafı, sepet), hedef köşede.
- **Game UX:** görev yazısı "biri yeter" der; ipucu üç yolu birden sayar.
- **Audio Design:** radyo müziği 3B radyodan (Sv10 ile aynı bileşen).
- **Polish:** rulo yükseğe kalkınca plan değişir ama çözümler geçerli kalır; radyo bir kez sayılır.

## Test edilecekler
- Baloncuk şişesi raftan rahat alınıyor mu (1,55 m), çubuk yerde görünüyor mu?
- Ördek küvete konunca "ordek" planı başlıyor mu; çocuğa verilince kaza mı?
