# Test 27–120 raporu (2026-12-26)

Yöntem: her bölüm `SeviyeTest.Regresyon` ile ipucu yolundan oynandı (bitiş panosu = geçti; kaza, süre aşımı, konsol hatası = kaldı; çocuğun yolu NavMesh ile denetlendi), `Yaramaz/Seviye denetimi` veri denetimi (0 hata) ve `KusBakisi` kuşbakışı denetimi (görünürlük, erişim, çakışma, havada/yer altı, dokunma boyu) çalıştırıldı. Seviye 27 gerçek parmak nişanıyla (ışın) ve yanlış hamleyle (çocuğa su) ayrıca oynandı.

Görüntüler: `Captures/2026-12-26_Test27_120/` (git dışı); kuşbakışı kareleri `MischiefAtHome_Derleme/Kontrol/kusbakisi/kb_###.png` ve `kam_###.png`.

Özet: 94 bölümün hepsi ipucu yolundan bitirildi (konsol hatası 0). 70 temiz, 9 düzeltildi, 14 geçti ama görsel notu var (çoğu 2026-12-22 denetiminden beri duran küçük uyarılar), 1 tasarım kararı bekliyor. Kuşbakışı gürültüsü ("sırtı dönük başlıyor", "duvara dönük başlıyor", kullanılmayan çift kimlik, kapı önü, pop-up adımlarında "son ipucu adımı eşleşmiyor", bilerek saklı eşya, ulaşılmayan döşeme köşesi) tabloya alınmadı.

2. tur (aynı gün): görsel notlar düzeltildi (öncelik sırasıyla: örtülen eşyalar, iç içe geçmeler, açılış kadrajı, Seviye 27 görselleri, dokunma alanı ölçümü, çarşaf, bekleme ipuçları). Değişen 9 bölüm (27, 30, 36, 38, 50, 71, 89, 111, 113) yeniden oynandı, hepsi GEÇTİ; kuşbakışı denetimi bu bölümlerde yeniden çalıştırıldı, giderilen uyarılar kalktı. Seviye verisi hem `Resources/Bolumler/*.asset` hem `SeviyeMetinleri/*.json` (dışa aktarım) olarak güncellendi.

| Bölüm | Durum | Bulunan | Düzeltilen | Görüntü |
|---|---|---|---|---|
| 27 `Yp27_Hortum` | Düzeltildi | ipucu yolu GEÇTİ (11 sn); bildirilen hata: geçilemiyordu — hortum nişanı yalnız 0,4 m yükseklikteki düzlemde ölçülüyordu, daldaki top (1,68 m) parmakla vurulamıyordu; hortum ile top aynı dikey karede değildi (44° ayrı, görüş 36°); çocuk kapı önünden, hortumun yanından başlıyordu; kaza türü Toz çıkıyordu; uyarı yedekTop(G) ekranda küçük (32 px); uyarı saksi3 havada (30 cm boşluk) | AkisKonisi ışınla hedef kilidi + çocuğa ışınla ıslatma; açılış kadrajı aletin ilk hedefini de sığdırır (EvKamerasi.OdaklaArac); hortum (-0,2;0;0,9) 190°, çocuk sabit (-0,5;0;-0,4) 60°; kaza izi Su/Çamur. Gerçek nişanla 3 yıldız (1,4 + 1,9 sn), yanlış hamle (çocuğa su) kaza; 2. tur: çamur yassı kareler yerine organik çamur birikintisi (bahçe çamurunun leke ağları + topaklar), tabanca su sıkarken makaradaki yuvasında kalıyor (havada süzülmüyor), çocuk makaranın önünden alındı (-0,3;0;-0,75), yol aynı (1,64 m). Gerçek nişanla yeniden kazanıldı | SS13, SS16, SS17, SS21 (tabanca makarada), SS22, kam_027.png |
| 28 `Yn28_Ucurtma` | Temiz | ipucu yolu GEÇTİ (21 sn) | — | kam_028.png |
| 29 `Yp29_Sebil` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_029.png |
| 30 `Yn30_Izler` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (34 sn); veri denetimi: 'hazir' bekleme durumunda ipucu yok (oynanışı engellemiyor) | bekleme durumuna kısa 'bekle' ipucu yazısı (yn30.ipucu.hazir; tr+en, 9 dil gece listesinde); yeniden oynandı: GEÇTİ | kam_030.png |
| 31 `Sv20` | Geçti, görsel not | ipucu yolu GEÇTİ (11 sn); dokunma ölçüldü: su kabı dokunma küresi 13 cm, ~87 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı suKabi(G) ekranda küçük (43 px) | — | kam_031.png |
| 32 `Sv32` | Temiz | ipucu yolu GEÇTİ (19 sn); çarşaf çamaşır ipinde asılı ('havada' uyarısı yanlış); uyarı carsaf havada (99 cm boşluk) | — | kam_032.png |
| 33 `Sv33` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_033.png |
| 34 `Sv38` | Geçti, görsel not | ipucu yolu GEÇTİ (29 sn); dokunma ölçüldü: akvaryum ışığı düğmesi 8 cm, ~56 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı akvaryumIsigi(G) ekranda küçük (29 px) | — | kam_034.png |
| 35 `Sv34` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_035.png |
| 36 `Yp36_Baba` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (20 sn); veri denetimi: 'ninni, uyku' bekleme durumlarında ipucu yok (oynanışı engellemiyor) | bekleme durumuna kısa 'bekle' ipucu yazısı (yp36.ipucu.ninni, yp36.ipucu.uyku; tr+en, 9 dil gece listesinde); yeniden oynandı: GEÇTİ | kam_036.png |
| 37 `Yp37_Sut` | Geçti, görsel not | ipucu yolu GEÇTİ (20 sn); dokunma ölçüldü: ışık düğmesi 8 cm, ~59 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı isik(G) ekranda küçük (38 px) | — | kam_037.png |
| 38 `Yp38_Gece` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (14 sn); veri denetimi: 'kuru, kuruKlozet' bekleme durumlarında ipucu yok (oynanışı engellemiyor); uyarı kopukYeri(2,3) kapalı dolap/çekmece içinde | bekleme durumuna kısa 'bekle' ipucu yazısı (yp38.ipucu.kuru, yp38.ipucu.kuruKlozet; tr+en, 9 dil gece listesinde); yeniden oynandı: GEÇTİ | kam_038.png |
| 39 `Sv39` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_039.png |
| 40 `Yp40_Final` | Temiz | ipucu yolu GEÇTİ (21 sn) | — | kam_040.png |
| 41 `D2_41_SismeYatak` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_041.png |
| 42 `D2_42_BalkonSepeti` | Temiz | ipucu yolu GEÇTİ (7 sn) | — | kam_042.png |
| 43 `D2_43_TatilValizi` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_043.png |
| 44 `D2_44_KilerRuzgar` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_044.png |
| 45 `D2_45_BalkonZili` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_045.png |
| 46 `D2_46_VidaliRobot` | Geçti, görsel not | ipucu yolu GEÇTİ (15 sn); dokunma ölçüldü: pil dokunma küresi 15 cm, ekranda ~102 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı pil(2a) ekranda küçük (39 px) | — | kam_046.png |
| 47 `D2_47_KurabiyeKoku` | Geçti, görsel not | ipucu yolu GEÇTİ (15 sn); dokunma ölçüldü: elma dokunma küresi 16 cm, ~124 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı elma(G) ekranda küçük (44 px) | — | kam_047.png |
| 48 `D2_48_MakyajFinal` | Geçti, görsel not | ipucu yolu GEÇTİ (21 sn); dokunma ölçüldü: pil dokunma küresi 15 cm, ~116 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı pil(4a) ekranda küçük (43 px) | — | kam_048.png |
| 49 `D2_49_SismeHavuz` | Temiz | ipucu yolu GEÇTİ (12 sn); hortum ışın kilidi denendi: havuz ve kapı tuzağı kendilerine kilitleniyor, tuzak gerçek hedefin önüne geçmiyor | — | kam_049.png |
| 50 `D2_50_CatiBonus` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (7 sn); yatak başı arka duvara 10 cm giriyordu; hasır sepetin taban çarpıştırıcısı zemine 6 cm giriyordu | yatak (ve üstündeki 5 eşya, çocuğun başlangıcı) 15 cm öne; sepet tabanı -0,02..0,06 (YnHasirSepet, kod + prefab); yeniden oynandı: GEÇTİ, kuşbakışı uyarısı kalktı | kam_050.png |
| 51 `D2_51_BuharliAyna` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_051.png |
| 52 `D2_52_DolasikKablo` | Geçti, görsel not | ipucu yolu GEÇTİ (13 sn); uyarı hedef kanepe: yol kısmi ama hedefe 0,57 m yaklaşıyor | — | kam_052.png |
| 53 `D2_53_BalkonCicek` | Temiz | ipucu yolu GEÇTİ (20 sn) | — | kam_053.png |
| 54 `D2_54_KilerRecel` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_054.png |
| 55 `D2_55_RecelPanik` | Temiz | ipucu yolu GEÇTİ (14 sn); kuşbakışı 'kosul örtülü' uyarısı yanlış: kosul görünmez bir mantık düğümü (KosulBirlestir), eşya değil; uyarı kosul(A) kameradan tamamen örtülü (önünde: masa/Masa; yol: D2_Kosul) | — | kam_055.png |
| 56 `D2_56_AtolyeFinal` | Geçti, görsel not | ipucu yolu GEÇTİ (17 sn); uyarı hedef priz: yaklaşma noktası yürünür zeminden 0,7 m uzak | — | kam_056.png |
| 57 `D2_57_KapiBalon` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_057.png |
| 58 `D2_58_BisikletPompa` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_058.png |
| 59 `D2_59_HazineOku` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_059.png |
| 60 `D2_60_UtuFisi` | Temiz | ipucu yolu GEÇTİ (14 sn); 'araba ↔ çizme iç içe' bilerek: kurmalı araba çizmenin içinde saklı (görünmez); dokunulmadı; uyarı iç içe: araba ↔ cizme (11 cm) | — | kam_060.png |
| 61 `D2_61_SimSupurge` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_061.png |
| 62 `D2_62_BalkonBonus` | Geçti, görsel not | ipucu yolu GEÇTİ (7 sn); hortum ışın kilidi denendi: hedef ve tuzak ayrı ayrı kilitleniyor; uyarı hedef saksi: yaklaşma noktası yürünür zeminden 1,1 m uzak | — | kam_062.png |
| 63 `D2_63_DusAlarm` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_063.png |
| 64 `D2_64_FirtinaFinal` | Çözüldü (2026-12-26) | ipucu yolu GEÇTİ (15 sn); ilk hedef (çarşaf) açılışta karede yok: çocukla arası kameradan 53°, dikey karenin yatay görüşü ~34°. Benzer yürüme yolu (≥2 m) olan hiçbir başlangıç ikisini aynı kareye sığdırmıyor (en iyisi yolu 2,7 m'den 1,3 m'ye indiriyor = zorluk değişir). Çarşaf ipte asılı ('havada' uyarısı yanlış); uyarı ilk hedef carsaf ilk karede değil (hedef -40°/9°, çocuk 13°/-9°; yarı görüş 17°/33°); uyarı carsaf havada (98 cm boşluk) | Kullanıcı kararı "kamera hedefe kaysın": genel hedef bakışı kuralı (GDD bölüm başı kamera). Not: bölüm girişi zaten hedefte açılıp çocuğa dönüyordu (1,2 + 0,9 sn); ölçüm (Kuşbakışı) yalnız son kareye bakıyordu. Tekrar oynayışta bakış 0,5 + 0,5 sn'den 0,8 + 0,8 sn'ye çıktı (yalnız ilk hedefi son kareye sığmayan bölümlerde). Başlangıç ve yol aynı; bakış bitene dek bölüm başlamaz. Doğrulama: 64 açılışında çarşaf karede (vp x 0,50 → 0,27, ~1,4 sn), sonra çocuğa dönüş; 67'de (hedef karede) akış değişmedi (0,5 + 0,5) | kam_064.png, Captures/2026-12-26_Bolum64 |
| 65 `D2_65_LavantaParfum` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_065.png |
| 66 `D2_66_CatiGramofon` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_066.png |
| 67 `D2_67_GarajYikama` | Temiz | ipucu yolu GEÇTİ (14 sn); hortum ışın kilidi denendi; açılış karesinde çocuk, hedef, ilk araç ve hortum hedefi birlikte görünüyor (7. sn'deki ölçüm çocuk takibinden sonraydı) | — | kam_067.png |
| 68 `D2_68_VantilatorFis` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_068.png |
| 69 `D2_69_FindikEzmesi` | Geçti, görsel not | ipucu yolu GEÇTİ (34 sn); dokunma ölçüldü: elma dokunma küresi 15 cm, ~118 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı elma(G) ekranda küçük (42 px) | — | kam_069.png |
| 70 `D2_70_TamirHediye` | Temiz | ipucu yolu GEÇTİ (19 sn) | — | kam_070.png |
| 71 `D2_71_CatiMerdiven` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (16 sn); yumak dresuarın arkasında, kameradan %22 görünüyordu | yumak 18 cm kaydırıldı (aynı yüzeyde), görünürlük %89; yeniden oynandı: GEÇTİ | kam_071.png |
| 72 `D2_72_HazineFinal` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_072.png |
| 73 `D2_73_GeceEbeveyn` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_073.png |
| 74 `D2_74_YildizBalkon` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_074.png |
| 75 `D2_75_TarcinSutu` | Temiz | ipucu yolu GEÇTİ (22 sn) | — | kam_075.png |
| 76 `D2_76_GeceMisir` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_076.png |
| 77 `D2_77_GeceCamasir` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_077.png |
| 78 `D2_78_GeceBuhar` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_078.png |
| 79 `D2_79_KaranlikCati` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_079.png |
| 80 `D2_80_BuyukFinal` | Geçti, görsel not | ipucu yolu GEÇTİ (23 sn); dokunma ölçüldü: pil yatağın altında (gizli çözüm eşyası); ±0,5 m içinde görünür yer yok, yerinde bırakıldı; dokunma küresi 12 cm, ~106 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı pil(G) kameradan çoğu örtülü (%22; önünde: D2_CiftYatak/Iskelet); uyarı pil(G) ekranda küçük (40 px) | — | kam_080.png |
| 81 `D3_81_TipaAnahtar` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_081.png |
| 82 `D3_82_LimonataTezgah` | Temiz | ipucu yolu GEÇTİ (19 sn) | — | kam_082.png |
| 83 `D3_83_KumdakiDuduk` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_083.png |
| 84 `D3_84_BuyukanneRadyo` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_084.png |
| 85 `D3_85_FincanKulesi` | Temiz | ipucu yolu GEÇTİ (13 sn) | — | kam_085.png |
| 86 `D3_86_RanzaYelkenli` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_086.png |
| 87 `D3_87_GunesAynasi` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_087.png |
| 88 `D3_88_IlkGunFinal` | Temiz | ipucu yolu GEÇTİ (24 sn) | — | kam_088.png |
| 89 `D3_89_DarBoruYildiz` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (19 sn); hortum ışın kilidi denendi: dar boru ve tuzak ayrı kilitleniyor (7. sn'de kadraj dışında); yıldız dokunma küresi 13 cm, ~83 px (küçük hedef dairesi devrede); uyarı yildiz(2) ekranda küçük (39 px) | şezlong iskeleye 6 cm giriyordu → 14 cm kaydırıldı (çakışma yok); yeniden oynandı: GEÇTİ | kam_089.png |
| 90 `D3_90_MeyveBonus` | Temiz | ipucu yolu GEÇTİ (7 sn); kuşbakışı 'deniz kabuğu/kurabiye havada' uyarısı yanlış: çalışırken ölçüldü, ikisi de hamak kumaşında duruyor (y 0,52 / 0,68); denetimin ışını kumaş ağını kaçırıyor; uyarı iç içe: oda/VerandaCarpisma ↔ sepet (6 cm); uyarı denizKabugu havada (45 cm boşluk); uyarı kurabiye havada (62 cm boşluk) | — | kam_090.png |
| 91 `D3_91_KumbaraLabirent` | Temiz | ipucu yolu GEÇTİ (16 sn) | — | kam_091.png |
| 92 `D3_92_DortHediye` | Temiz | ipucu yolu GEÇTİ (15 sn) | — | kam_092.png |
| 93 `D3_93_BorekVeranda` | Temiz | ipucu yolu GEÇTİ (14 sn) | — | kam_093.png |
| 94 `D3_94_KumKalesi` | Temiz | ipucu yolu GEÇTİ (16 sn); hortum ışın kilidi denendi; ilk adımın aracı dedektör (hortum sonraki adım), açılışta ilk hedef ve dedektör karede | — | kam_094.png |
| 95 `D3_95_HamurPanik` | Temiz | ipucu yolu GEÇTİ (15 sn); kuşbakışı 'kosul örtülü' uyarısı yanlış: kosul görünmez bir mantık düğümü (KosulBirlestir), eşya değil; uyarı kosul(A) kameradan tamamen örtülü (önünde: masa/Masa; yol: D2_Kosul) | — | kam_095.png |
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
| 109 `D3_109_KusBanyosu` | Geçti, görsel not | ipucu yolu GEÇTİ (8 sn); hortum ışın kilidi denendi: hedef ve tuzak ayrı kilitleniyor; dokunma ölçüldü: yem dokunma küresi 17 cm, ~97 px (2340 px boy); ekranda 48 px'ten küçük eşyaya Dokunma.KucukHedefSec en az ~7 mm çaplı daire veriyor → yeterli, büyütme gerekmedi; uyarı yem(G) ekranda küçük (44 px) | — | kam_109.png |
| 110 `D3_110_BuyukannePasta` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_110.png |
| 111 `D3_111_KuvetKablo` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (19 sn); oyuncak tekne küvetin kenarının arkasında, %22 görünüyordu | tekne küvet içinde 11 cm kaydırıldı, görünürlük %78; yeniden oynandı: GEÇTİ | kam_111.png |
| 112 `D3_112_PanayirFinal` | Temiz | ipucu yolu GEÇTİ (12 sn) | — | kam_112.png |
| 113 `D3_113_GeceLabirent` | Düzeltildi (2. tur) | ipucu yolu GEÇTİ (15 sn); pencere kolu/kilidi ranzanın arkasında, %33 görünüyordu | kol aynı pencere kanadında 10 cm sağa, 15 cm yukarı; görünürlük %100; yeniden oynandı: GEÇTİ | kam_113.png |
| 114 `D3_114_UyuyanBuyukanne` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_114.png |
| 115 `D3_115_GeceBalina` | Temiz | ipucu yolu GEÇTİ (9 sn) | — | kam_115.png |
| 116 `D3_116_KaranlikKum` | Temiz | ipucu yolu GEÇTİ (30 sn) | — | kam_116.png |
| 117 `D3_117_GeceDondurma` | Temiz | ipucu yolu GEÇTİ (14 sn); kuşbakışı 'kosul örtülü' uyarısı yanlış: kosul görünmez bir mantık düğümü (KosulBirlestir), eşya değil; uyarı kosul(A) kameradan tamamen örtülü (önünde: masa/Masa; yol: D2_Kosul) | — | kam_117.png |
| 118 `D3_118_GeceSuKilit` | Geçti, görsel not | ipucu yolu GEÇTİ (25 sn); uyarı dolap(1,2,3) kapalı dolap/çekmece içinde | — | kam_118.png |
| 119 `D3_119_GeceDenizalti` | Temiz | ipucu yolu GEÇTİ (20 sn) | — | kam_119.png |
| 120 `D3_120_TatilFinal` | Temiz | ipucu yolu GEÇTİ (21 sn) | — | kam_120.png |
