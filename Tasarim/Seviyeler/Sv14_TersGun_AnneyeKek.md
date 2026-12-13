# Sv14R: Mutfak, "Ters Gün: Anneye Kek"

- **Yer:** Dünya 1 · Bölüm 2 "Öğle Telaşı", 14. seviye (Ters Gün, nefes). **Tür:** Zincirleme. **Zorluk:** 3.
- **Fiil:** F9 tersi (yardım et: güvenli araç ver, tehlikeyi önden kapat).
- **Kod:** `SahneKurucu.Dunya1_B2.cs` (`Sv14`, `B2TabureYeriKur`, `B2KekKasesiKur`). Yeni modeller `Esya/B2_TabureYeri`, `Esya/B2_KekKasesi`; simge `kalp` (Ters Gün), `b2Kek` (harita/rapor için üretildi).
- **Görev:** "Ters Gün! Anneye kek yapacak: ona yardım et!" **Bitiş:** "Kek hamuru hazır: anneye kocaman sürpriz!" **Kamera:** MUTFAK · KAM 3.
- **Niyet:** yeşil (0,36; 0,66; 0,42) + kalp, her planda.

## Güdü
Çocuk anneye kek yapmak istiyor. Önce "fırını ısıtacak" (ocak düğmesi), sonra tezgâhtaki kek kasesini karıştıracak ama boyu yetmiyor: sandalye çekecek.

## Kural
Ters Gün: çocuğu durdurmuyorsun, **yardım ediyorsun**. Her tehlikeli adımın güvenli karşılığını sağla.

## Doğru çözüm
1. Tezgâhın üst çekmecesini aç, düğme kapağını ocağın düğmelerine tak (`Konuldu dugmeKapagi → ocakDugmesi`). Plan: "Ocak güvende! Şimdi kek kasesine uzanacak ama boyu yetmiyor!"
2. Tabureyi tezgâhın önündeki yere koy (`Konuldu tabure → tabureYeri`, ipucunda iki sarı ayak izi). Plan: "Tabure yerinde: kek karıştırma vakti!" Çocuk kaseye varır: **başarı**.
Tabureyi doğrudan çocuğa vermek de olur (`alir`).

Erken yardım: tabure 1. planda yerine konursa çocuk şaşırır (kaza yok), sırası gelince sayılır.

## Gizli çözümler (yıldız)
- 1. planda gaz vanasını kapat (Sv9'dan tanıdık): ocak zaten güvende, plan "kase"ye geçer.
- 2. planda kaseyi yere ya da masaya indir: "Kase boyunda: yerde kek atölyesi açıldı!" ya da kaseyi doğrudan çocuğa ver.

## Plandan küçük değişiklik (gerekçe)
Planda "tabureyi tezgâha koy" yazıyor. Tabureyi tezgâhın **üstüne** koymak fiziksel olarak tehlikeli (kule) ve oyunun erişim kuralıyla çelişir; doğru çözüm tabureyi **tezgâhın önüne** koymaktır. Bu yorum bir de ters köşe verir: tabure tezgâhın üstüne konursa çocuk kule kurar (`tezgahTabure` kazası). İpucu ayak izleriyle yeri açıkça gösterir.

## Yanlış hamleler

| Hamle | Kaza | Not |
|---|---|---|
| Düğme kapağını çocuğa vermek | `kapakCocuk` | hemen |
| Tabureyi tezgâhın üstüne koymak | `tezgahTabure` | ertelenir (ters köşe) |
| Kaseyi ocağın üstüne koymak | `kaseOcak` | ertelenir |
| Unu çocuğa vermek | `un` | hemen |
| Kaseyi düşürüp kırmak | `kirildi` | |
| Hiçbir şey yapmamak | `firin` / `sandalye` | ağır çekim biter |

## Kazalar
- `firin`: Fırını ısıtacaktı: tık tık tık! Çakmak öttü, anne mutfağa ışınlandı!
- `kapakCocuk`: Düğme kapağını şapka yaptı, düğmeye uzandı: tık tık tık!
- `sandalye`: Sandalyeyi sürükledi, üstüne çıktı: sandalye sallandı, hamur tavana yapıştı!
- `tezgahTabure`: Tabure tezgâhın üstünde: kule kurdu, tırmandı, kase uçtu!
- `kaseOcak`: Kase ocağın üstünde: "Pişsin!" diye kaşıkla vurdu, hamur duvara!
- `un`: Unu eline verdin: "Kek için!" Paketi salladı, mutfakta kar fırtınası!
- `kirildi`: Çat! Bir şey yere düştü: kek hayali de onunla gitti.

## İpucu
1. plan: çekmece (kapalıysa) ve ocak düğmeleri parlar, "Tezgâhın üst çekmecesindeki düğme kapağını ocağın düğmelerine tak."
2. plan: tabure ve ayak izleri parlar, "Tabureyi tezgâhın önündeki ayak izlerine koy: kek karıştırma kulesi!"

## Ağır çekim
İki yardım planında `agirCekim = 20`, `agirCekimMesafe = 2,5`, `hizCarpani 0,8`. Sevinç planlarında yok.

## Yerleşim (Mutfak, ortak yerleşim)
`MtfOrtakYerlesim("MtfTezgahCekmeceli")` (kilitsiz çekmeceli tezgâh sağ duvarda). Üst çekmecede düğme kapağı; tezgâhın üstünde kek kasesi (1,92; 0,9; 1,0) ve un paketi; önünde tabure yeri (1,42; 0; 0,95). Tabure dolap ile arka tezgâh arasında; gaz vanası arka duvarda 1,35 m; masada elma. Çocuk (0,8; -1,5)'ten ocağa bakar.

## Yeni modeller
- **B2_TabureYeri**: yerde nokta yuva (`tabureYeri`, yalnız tabure); işareti iki sarı ayak izi (taban + üç parmak), ipucunda görünür, tezgâha bakar.
- **B2_KekKasesi** (çap 25 cm seramik): arduvaz mavisi kâse (profil döndürme), ağzına kadar kek hamuru (hafif kubbe), kenardan iki damla, hamura batmış tahta kaşık. Kırılgan, kucak tutuşu.

## Altı eksen
- **Core Gameplay:** iki yardım sıralı; erken yardım cezalandırılmaz. Ters köşe tabure ve gizli "yere indir" seçeneği.
- **Game Feel:** kase kırılınca seramik parçaları ve hamur rengi; sevinçte çocuk kikirdeyip koşar.
- **Level Design:** düğme kapağı (tezgâh çekmecesi), kase (tezgâh üstü) ve tabure yeri aynı köşede: yardımın hepsi tek "aşçı köşesinde" toplanır; ocak karşı duvarda.
- **Game UX:** yeşil niyet + kalp; ayak izleri "taburenin yeri"ni yazısız anlatır.
- **Audio Design:** kaza sesleri kazanın yerinden 3B (genel sistem).
- **Polish:** çocuk karıştırırken taburenin yanında durur (içine girmez: yaklaşma 0,8 m).

## Test edilecekler
- Tabure ayak izlerine kolay oturuyor mu (yuva yarıçapı 0,32 m)?
- Çocuk 2. planda kaseye giderken taburenin yerini kapatıyor mu?
