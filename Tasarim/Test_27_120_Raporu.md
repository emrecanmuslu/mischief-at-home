# Test 27–120 raporu (2026-12-26)

Yöntem: her bölüm `SeviyeTest.Regresyon` ile ipucu yolundan oynandı (bitiş panosu = geçti; kaza, süre aşımı, konsol hatası = kaldı; çocuğun yolu NavMesh ile denetlendi), `Yaramaz/Seviye denetimi` veri denetimi (0 hata) ve `KusBakisi` kuşbakışı denetimi (görünürlük, erişim, çakışma, havada/yer altı, dokunma boyu) çalıştırıldı. Seviye 27 gerçek parmak nişanıyla (ışın) ve yanlış hamleyle (çocuğa su) ayrıca oynandı.

Görüntüler: `Captures/2026-12-26_Test27_120/` (git dışı); kuşbakışı kareleri `MischiefAtHome_Derleme/Kontrol/kusbakisi/kb_###.png` ve `kam_###.png`.

Özet: 94 bölümün hepsi ipucu yolundan bitirildi (konsol hatası 0). 67 temiz, 1 düzeltildi, 26 geçti ama görsel notu var (çoğu 2026-12-22 denetiminden beri duran küçük uyarılar), 0 tasarım kararı bekliyor. Kuşbakışı gürültüsü ("sırtı dönük başlıyor", "duvara dönük başlıyor", kullanılmayan çift kimlik, kapı önü, pop-up adımlarında "son ipucu adımı eşleşmiyor", bilerek saklı eşya, ulaşılmayan döşeme köşesi) tabloya alınmadı.

| Bölüm | Durum | Bulunan | Düzeltilen | Görüntü |
|---|---|---|---|---|
| 27 `Yp27_Hortum` | Düzeltildi | ipucu yolu GEÇTİ (11 sn); bildirilen hata: geçilemiyordu — hortum nişanı yalnız 0,4 m yükseklikteki düzlemde ölçülüyordu, daldaki top (1,68 m) parmakla vurulamıyordu; hortum ile top aynı dikey karede değildi (44° ayrı, görüş 36°); çocuk kapı önünden, hortumun yanından başlıyordu; kaza türü Toz çıkıyordu; uyarı yedekTop(G) ekranda küçük (32 px); uyarı saksi3 havada (30 cm boşluk) | AkisKonisi ışınla hedef kilidi + çocuğa ışınla ıslatma; açılış kadrajı aletin ilk hedefini de sığdırır (EvKamerasi.OdaklaArac); hortum (-0,2;0;0,9) 190°, çocuk sabit (-0,5;0;-0,4) 60°; kaza izi Su/Çamur. Gerçek nişanla 3 yıldız (1,4 + 1,9 sn), yanlış hamle (çocuğa su) kaza | SS13, SS16, SS17, kam_027.png |
| 28 `Yn28_Ucurtma` | Temiz | ipucu yolu GEÇTİ (21 sn) | — | kam_028.png |
| 29 `Yp29_Sebil` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_029.png |
| 30 `Yn30_Izler` | Temiz | ipucu yolu GEÇTİ (34 sn); veri denetimi: 'hazir' bekleme durumunda ipucu yok (oynanışı engellemiyor) | — | kam_030.png |
| 31 `Sv20` | Geçti, görsel not | ipucu yolu GEÇTİ (11 sn); uyarı suKabi(G) ekranda küçük (43 px) | — | kam_031.png |
| 32 `Sv32` | Geçti, görsel not | ipucu yolu GEÇTİ (19 sn); uyarı carsaf havada (99 cm boşluk) | — | kam_032.png |
| 33 `Sv33` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_033.png |
| 34 `Sv38` | Geçti, görsel not | ipucu yolu GEÇTİ (29 sn); uyarı akvaryumIsigi(G) ekranda küçük (29 px) | — | kam_034.png |
| 35 `Sv34` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_035.png |
| 36 `Yp36_Baba` | Temiz | ipucu yolu GEÇTİ (20 sn); veri denetimi: 'ninni, uyku' bekleme durumlarında ipucu yok (oynanışı engellemiyor) | — | kam_036.png |
| 37 `Yp37_Sut` | Geçti, görsel not | ipucu yolu GEÇTİ (20 sn); uyarı isik(G) ekranda küçük (38 px) | — | kam_037.png |
| 38 `Yp38_Gece` | Geçti, görsel not | ipucu yolu GEÇTİ (14 sn); veri denetimi: 'kuru, kuruKlozet' bekleme durumlarında ipucu yok (oynanışı engellemiyor); uyarı kopukYeri(2,3) kapalı dolap/çekmece içinde | — | kam_038.png |
| 39 `Sv39` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_039.png |
| 40 `Yp40_Final` | Temiz | ipucu yolu GEÇTİ (21 sn) | — | kam_040.png |
| 41 `D2_41_SismeYatak` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_041.png |
| 42 `D2_42_BalkonSepeti` | Temiz | ipucu yolu GEÇTİ (7 sn) | — | kam_042.png |
| 43 `D2_43_TatilValizi` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_043.png |
| 44 `D2_44_KilerRuzgar` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_044.png |
| 45 `D2_45_BalkonZili` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_045.png |
| 46 `D2_46_VidaliRobot` | Geçti, görsel not | ipucu yolu GEÇTİ (15 sn); uyarı pil(2a) ekranda küçük (39 px) | — | kam_046.png |
| 47 `D2_47_KurabiyeKoku` | Geçti, görsel not | ipucu yolu GEÇTİ (15 sn); uyarı elma(G) ekranda küçük (44 px) | — | kam_047.png |
| 48 `D2_48_MakyajFinal` | Geçti, görsel not | ipucu yolu GEÇTİ (21 sn); uyarı pil(4a) ekranda küçük (43 px) | — | kam_048.png |
| 49 `D2_49_SismeHavuz` | Temiz | ipucu yolu GEÇTİ (12 sn); hortum ışın kilidi denendi: havuz ve kapı tuzağı kendilerine kilitleniyor, tuzak gerçek hedefin önüne geçmiyor | — | kam_049.png |
| 50 `D2_50_CatiBonus` | Geçti, görsel not | ipucu yolu GEÇTİ (7 sn); uyarı iç içe: oda/Zemin ↔ sepet (6 cm); uyarı iç içe: oda/DuvarArka ↔ yatakKenari (10 cm); uyarı iç içe: oda/Supurgelik ↔ yatakKenari (10 cm) | — | kam_050.png |
| 51 `D2_51_BuharliAyna` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_051.png |
| 52 `D2_52_DolasikKablo` | Geçti, görsel not | ipucu yolu GEÇTİ (13 sn); uyarı hedef kanepe: yol kısmi ama hedefe 0,57 m yaklaşıyor | — | kam_052.png |
| 53 `D2_53_BalkonCicek` | Temiz | ipucu yolu GEÇTİ (20 sn) | — | kam_053.png |
| 54 `D2_54_KilerRecel` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_054.png |
| 55 `D2_55_RecelPanik` | Geçti, görsel not | ipucu yolu GEÇTİ (14 sn); uyarı kosul(A) kameradan tamamen örtülü (önünde: masa/Masa; yol: D2_Kosul) | — | kam_055.png |
| 56 `D2_56_AtolyeFinal` | Geçti, görsel not | ipucu yolu GEÇTİ (17 sn); uyarı hedef priz: yaklaşma noktası yürünür zeminden 0,7 m uzak | — | kam_056.png |
| 57 `D2_57_KapiBalon` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_057.png |
| 58 `D2_58_BisikletPompa` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_058.png |
| 59 `D2_59_HazineOku` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_059.png |
| 60 `D2_60_UtuFisi` | Geçti, görsel not | ipucu yolu GEÇTİ (14 sn); uyarı iç içe: araba ↔ cizme (11 cm) | — | kam_060.png |
| 61 `D2_61_SimSupurge` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_061.png |
| 62 `D2_62_BalkonBonus` | Geçti, görsel not | ipucu yolu GEÇTİ (7 sn); hortum ışın kilidi denendi: hedef ve tuzak ayrı ayrı kilitleniyor; uyarı hedef saksi: yaklaşma noktası yürünür zeminden 1,1 m uzak | — | kam_062.png |
| 63 `D2_63_DusAlarm` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_063.png |
| 64 `D2_64_FirtinaFinal` | Geçti, görsel not | ipucu yolu GEÇTİ (15 sn); uyarı ilk hedef carsaf ilk karede değil (hedef -40°/9°, çocuk 13°/-9°; yarı görüş 17°/33°); uyarı carsaf havada (98 cm boşluk) | — | kam_064.png |
| 65 `D2_65_LavantaParfum` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_065.png |
| 66 `D2_66_CatiGramofon` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_066.png |
| 67 `D2_67_GarajYikama` | Temiz | ipucu yolu GEÇTİ (14 sn); hortum ışın kilidi denendi: hedef kendine kilitleniyor (7. sn'de kadraj dışında; oyuncu çevirir) | — | kam_067.png |
| 68 `D2_68_VantilatorFis` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_068.png |
| 69 `D2_69_FindikEzmesi` | Geçti, görsel not | ipucu yolu GEÇTİ (34 sn); uyarı elma(G) ekranda küçük (42 px) | — | kam_069.png |
| 70 `D2_70_TamirHediye` | Temiz | ipucu yolu GEÇTİ (19 sn) | — | kam_070.png |
| 71 `D2_71_CatiMerdiven` | Geçti, görsel not | ipucu yolu GEÇTİ (16 sn); uyarı yumak(G) kameradan çoğu örtülü (%22; önünde: KrdKonsol/Dresuar) | — | kam_071.png |
| 72 `D2_72_HazineFinal` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_072.png |
| 73 `D2_73_GeceEbeveyn` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_073.png |
| 74 `D2_74_YildizBalkon` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_074.png |
| 75 `D2_75_TarcinSutu` | Temiz | ipucu yolu GEÇTİ (22 sn) | — | kam_075.png |
| 76 `D2_76_GeceMisir` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_076.png |
| 77 `D2_77_GeceCamasir` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_077.png |
| 78 `D2_78_GeceBuhar` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_078.png |
| 79 `D2_79_KaranlikCati` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_079.png |
| 80 `D2_80_BuyukFinal` | Geçti, görsel not | ipucu yolu GEÇTİ (23 sn); uyarı pil(G) kameradan çoğu örtülü (%22; önünde: D2_CiftYatak/Iskelet); uyarı pil(G) ekranda küçük (40 px) | — | kam_080.png |
| 81 `D3_81_TipaAnahtar` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_081.png |
| 82 `D3_82_LimonataTezgah` | Temiz | ipucu yolu GEÇTİ (19 sn) | — | kam_082.png |
| 83 `D3_83_KumdakiDuduk` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_083.png |
| 84 `D3_84_BuyukanneRadyo` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_084.png |
| 85 `D3_85_FincanKulesi` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_085.png |
| 86 `D3_86_RanzaYelkenli` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_086.png |
| 87 `D3_87_GunesAynasi` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_087.png |
| 88 `D3_88_IlkGunFinal` | Temiz | ipucu yolu GEÇTİ (24 sn) | — | kam_088.png |
| 89 `D3_89_DarBoruYildiz` | Geçti, görsel not | ipucu yolu GEÇTİ (19 sn); hortum ışın kilidi denendi: dar boru ve tuzak ayrı kilitleniyor (7. sn'de kadraj dışında); uyarı yildiz(2) ekranda küçük (39 px); uyarı iç içe: D3_Sezlong ↔ oda/IskeleCarpisma (6 cm) | — | kam_089.png |
| 90 `D3_90_MeyveBonus` | Temiz | ipucu yolu GEÇTİ (7 sn); kuşbakışı 'deniz kabuğu/kurabiye havada' uyarısı yanlış: çalışırken ölçüldü, ikisi de hamak kumaşında duruyor (y 0,52 / 0,68); denetimin ışını kumaş ağını kaçırıyor; uyarı iç içe: oda/VerandaCarpisma ↔ sepet (6 cm); uyarı denizKabugu havada (45 cm boşluk); uyarı kurabiye havada (62 cm boşluk) | — | kam_090.png |
| 91 `D3_91_KumbaraLabirent` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_091.png |
| 92 `D3_92_DortHediye` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_092.png |
| 93 `D3_93_BorekVeranda` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_093.png |
| 94 `D3_94_KumKalesi` | Temiz | ipucu yolu GEÇTİ (16 sn); hortum ışın kilidi denendi: iki hedef ayrı kilitleniyor | — | kam_094.png |
| 95 `D3_95_HamurPanik` | Geçti, görsel not | ipucu yolu GEÇTİ (15 sn); uyarı kosul(A) kameradan tamamen örtülü (önünde: masa/Masa; yol: D2_Kosul) | — | kam_095.png |
| 96 `D3_96_CaySaatiFinal` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_096.png |
| 97 `D3_97_TavsanGolge` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_097.png |
| 98 `D3_98_PlajCantasi` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_098.png |
| 99 `D3_99_SallananFanus` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_099.png |
| 100 `D3_100_TelsizYuz` | Temiz | ipucu yolu GEÇTİ (17 sn); hortum ışın kilidi denendi: hedef ve tuzak ayrı kilitleniyor | — | kam_100.png |
| 101 `D3_101_YuzenKilit` | Geçti, görsel not | ipucu yolu GEÇTİ (17 sn); uyarı kilit(1,2,3,→3a) kapalı dolap/çekmece içinde | — | kam_101.png |
| 102 `D3_102_SismeKablo` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_102.png |
| 103 `D3_103_YastikDedektor` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_103.png |
| 104 `D3_104_AvluFinal` | Temiz | ipucu yolu GEÇTİ (21 sn); hortum ışın kilidi denendi | — | kam_104.png |
| 105 `D3_105_RecelDenge` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_105.png |
| 106 `D3_106_YazlikBonus` | Temiz | ipucu yolu GEÇTİ (7 sn) | — | kam_106.png |
| 107 `D3_107_PlajKutuVana` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_107.png |
| 108 `D3_108_KumsalKacagi` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_108.png |
| 109 `D3_109_KusBanyosu` | Geçti, görsel not | ipucu yolu GEÇTİ (8 sn); hortum ışın kilidi denendi: hedef ve tuzak ayrı kilitleniyor; uyarı yem(G) ekranda küçük (44 px) | — | kam_109.png |
| 110 `D3_110_BuyukannePasta` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_110.png |
| 111 `D3_111_KuvetKablo` | Geçti, görsel not | ipucu yolu GEÇTİ (19 sn); uyarı tekne(3a) kameradan çoğu örtülü (%22; önünde: kuvet/Kuvet) | — | kam_111.png |
| 112 `D3_112_PanayirFinal` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_112.png |
| 113 `D3_113_GeceLabirent` | Geçti, görsel not | ipucu yolu GEÇTİ (15 sn); uyarı pencereKilidi(1,2) kameradan çoğu örtülü (%22; önünde: D3_Ranza/Iskelet) | — | kam_113.png |
| 114 `D3_114_UyuyanBuyukanne` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_114.png |
| 115 `D3_115_GeceBalina` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_115.png |
| 116 `D3_116_KaranlikKum` | Temiz | ipucu yolu GEÇTİ (30 sn) | — | kam_116.png |
| 117 `D3_117_GeceDondurma` | Geçti, görsel not | ipucu yolu GEÇTİ (14 sn); uyarı kosul(A) kameradan tamamen örtülü (önünde: masa/Masa; yol: D2_Kosul) | — | kam_117.png |
| 118 `D3_118_GeceSuKilit` | Geçti, görsel not | ipucu yolu GEÇTİ (25 sn); uyarı dolap(1,2,3) kapalı dolap/çekmece içinde | — | kam_118.png |
| 119 `D3_119_GeceDenizalti` | Temiz | ipucu yolu GEÇTİ (20 sn) | — | kam_119.png |
| 120 `D3_120_TatilFinal` | Temiz | ipucu yolu GEÇTİ (21 sn) | — | kam_120.png |
