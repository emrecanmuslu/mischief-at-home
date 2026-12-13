# Sv10: Banyo, "Dans Pisti"

- **Yer:** Dünya 1 · Bölüm 2 "Öğle Telaşı", 10. seviye. **Tür:** Zincirleme (iki plan). **Zorluk:** 3.
- **Fiil:** F8 Sesle çek (dikkat dağıt). İlk kez öğretilir.
- **Kod:** `SahneKurucu.Dunya1_B2.cs` (`Sv10`, `B2RadyoKur`, `B2SampuanKur`, `B2CorapKur`), bileşen `Assets/_Oyun/Kod/Dunya/Seviye/B2_Radyo.cs`. Yeni modeller `Esya/B2_Radyo`, `Esya/B2_Sampuan`, `Esya/B2_Corap`; yeni simge `b2Sabun` (dans planında var olan `muzik`).
- **Görev:** "Çocuk sabunla banyoyu kaydırak yapacak!" **Bitiş:** "Pist kupkuru, dans kralı sahnede!" **Kamera:** BANYO · KAM 3.

## Güdü
Lavabonun sağ arkasındaki pembe sabun. Çocuk sabunu yere sürtüp banyoyu buz pistine çevirecek (parmak ucunda, `hizCarpani 0,8`).

## Kural
Sabun çocuğun yetiştiği her yerde kazadır (1,2 m altı). Ama asıl ders: **onu başka bir şeyle çek.** Klozetin rezervuarında eski bir ahşap radyo duruyor; açılınca müzik başlar, çocuk sabunu unutur, radyonun dibine koşup dans eder.

## Doğru çözüm
1. Radyoya kısa dokun (`Dokunuldu radyo → calisti`). Kadran sıcak sarı yanar, hoparlör ritimle kabarır, notalar süzülür, bölüm müziği radyonun yerinden 3B çalmaya başlar.
2. Plan: "Müzik başladı: banyo dans pisti oldu!" Çocuk koşar (`kosar`), radyonun dibinde ritme zıplar: **başarı**.

## Uzun yol (mantıklı, doğru)
1. Sabunu yükseğe kaldır (aynalı dolap içi/kapalı, küvet üstü raf, 1,2 m üstü) → plan "Sabun yukarıda: şimdi küvetteki şampuana gidiyor!"
2. Şampuanı da yükseğe kaldır → **başarı**. (Bu planda da radyo çözer.)

## Gizli çözüm (yıldız)
Çamaşır sepetinin üstündeki **yün çorabı** çocuğa ver (ya da yere bırak): çorapları giyip kuru zeminde "kuru kaydırak" yapar, sabunu unutur (`alir`, `gizli`).

## Yanlış hamleler

| Hamle | Kaza | Not |
|---|---|---|
| Sabunu sepete / küvete / klozet kapağına | `sepet` / `kuvet` / `klozet` | ertelenir (1. planda); geri alınırsa düzelir |
| Sabunu lavabo dolabına (açık ya da kapalı) | `lavabo` | dolapta çocuk kilidi yok (Sv6'dan bilinen) |
| Sabunu yere / alçak bir yere | `alcak` | ertelenir |
| Sabunu çocuğa vermek | `cocuk` | hemen |
| 2. planda sabunu yeniden alçağa indirmek | (yere özgü) | hemen |
| Şampuanı alçağa ya da çocuğa | `sampuanAlcak` | çocuğa verince hemen; şampuan patlar, köpük |
| Hiçbir şey yapmamak | `kaydirak` / `sampuanKaydirak` | ağır çekim biter |

## Kazalar
- `kaydirak`: Sabunu yere sürttü: banyo buz pisti oldu, popo üstü vınnn!
- `sampuanKaydirak`: Şampuanı yere boşalttı: köpüklü kaydırak açıldı, bal kokulu vınnn! (şampuan patlar, köpük)
- `sepet`: Sabun sepette: çoraplarla ayakkabı cilası yaptı, yer pırıl pırıl kaygan!
- `kuvet`: Sabun küvette: küvet kaydırak oldu, kıyafetle içine daldı!
- `klozet`: Sabun klozet kapağında: kapak kızak oldu, sabun suya cup!
- `lavabo`: Lavabo dolabında çocuk kilidi yok: kapak açıldı, sabun piste çıktı!
- `alcak`, `cocuk`, `sampuanAlcak`: yere / verilişe özgü kısa sonlar.

## İpucu
1. plan: radyo parlar, "Klozetin üstündeki radyoya dokun: müzik başlarsa sabun unutulur!"
2. plan: radyo parlar, "Şampuanı da yukarı kaldır, ya da radyoyu aç: dans her şeyi unutturur."

## Ağır çekim
Sabun ve şampuan planlarında `agirCekim = 20`, `agirCekimMesafe = 2,5`. Dans planında yok (ödül hızlı gelsin).

## Yerleşim (Banyo, Seviye 6 ile aynı oda)
Arka duvar: lavabo (sabun sağ arkada), üstünde aynalı dolap, solda klozet (rezervuarda radyo; dört kısa ayağı sifon düğmesinin iki yanına basar), sağda havlu askısı. Sağ duvar: küvet (içinde şampuan ve lastik ördek), üstünde raf. Solda çamaşır sepeti (üstünde çorap). Ortada paspas. Çocuk kapıdan (0,9; -0,7) girer, gözü sabunda.

## Yeni modeller
- **B2_Radyo** (24 x 15 x 10 cm gövde, sapla 21 cm): ceviz kasa (ahşap malzeme), solda kumaş hoparlör ve önünde dört koyu ahşap çıta, sağda fildişi kadran (kırmızı ibre, beş çentik), iki koyu düğme, pirinç ayaklı deri taşıma sapı, dört kısa ayak. Üç nota (baş + sap + bayrak, sıcak kırık tonlar) başta gizli. Taşınabilir (`radyo`, tek el).
- **B2_Sampuan** (22 cm): bal rengi şişe, krem etiket (mürdüm çiçek), kahve kapak; `KopukPatlamasi` (krem köpük).
- **B2_Corap**: L biçimi yün çorap, hardal; burun, topuk ve iki konç bandı kiremit.

## B2_Radyo.cs
Kısa dokunuş: açılır, `Dokunuldu radyo → calisti` bir kez yayınlanır; açıkken yeniden dokunmak yalnız sarsar (cızırtı). Müzik: `Resources/Muzik/Oyun` klibi radyonun üstündeki 3B `AudioSource`tan (logaritmik sönüm, 0,8–9 m), bölüm müziğinin çaldığı yerden başlar (`timeSamples` eşlenir: iki ses üst üste binmez). Ayarlar'da müzik kapalıysa ses hiç yüklenmez, radyo yalnız görüntüyle çalar; ayar değişince (`Ayarlar.Degisti`) açılır/kapanır. Bölüm müziği sustuğunda (harita, menü) radyo da susar, dönünce eşlenip yine çalar. Bölüm sökülünce ses nesneyle biter. Ritim tek bir PrimeTween döngüsüyle (0,45 sn): notalar sırayla süzülür, çocuk radyonun 1,15 m yakınındaysa ritme zıplar (en çok 3 kez). Update yok. Sv15'te de kullanılır.

## Altı eksen
- **Core Gameplay:** saklamak (uzun yol) da çalışır ama iki hamle ister; sesle çekmek tek hamle. Oyuncu "her şeyi kaldırmak zorunda değilim" dersini alır.
- **Game Feel:** radyo açılınca sıçrar, kadran yanar, hoparlör nabız gibi kabarır, notalar süzülür; çocuk ritme zıplar.
- **Level Design:** radyo çocuğun yolunun tam karşısında, hedefin (lavabo) yanında: göz önünde ama "eşya" gibi değil "alet" gibi durur.
- **Game UX:** dans planında balonda müzik simgesi; plan yazısı başarıdan önce söyler.
- **Audio Design:** müzik radyonun yerinden 3B gelir, uzaklaştıkça söner; ayarlara uyar.
- **Polish:** radyo bir kez sayılır; harita/menüde susar; müzik kapalıyken görüntü yine çalışır.

## Test edilecekler
- Radyo telefonda kısa dokunuşla açılıyor mu (sürüklemeyle karışmıyor mu)?
- Müzik bölüm müziğiyle eşleşiyor mu, yankı/çift ses var mı? Haritaya dönüp gelince susup yeniden çalıyor mu?
- Radyonun ayakları rezervuarda sifon düğmesine değmeden oturuyor mu?
