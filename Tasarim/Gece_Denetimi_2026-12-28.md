# Gece Denetimi — Bölüm 50–120 (2026-12-28)

Kapsam: S50 (son hâli) ve S51–S120. Gündüz birlikte bulduğumuz türden sorunlara bakıldı: hikâye ve sahne tutarlılığı, adımların görünür etkisi, görünürlük, fiziksel iş, geri bildirim, yerleşim, ışık, tekrar ve ipucu zinciri.

Nasıl bakıldı:
- 71 bölümün verisi özetlendi ve üç ayrı okuma yapıldı (50–73, 74–97, 98–120).
- Yeni `KadrajDenetimi` aracı her bölümü açtı. Açılış kadrajında görünürlüğü, örtülmeyi, havada duran ve iç içe geçen nesneleri ölçtü.
- Rapor ve 71 ekran görüntüsü: `MischiefAtHome_Derleme/Kontrol/kadraj_denetimi.txt`, `Kontrol/kadraj/S050…S120.png`, toplu sayfalar `Kontrol/kadraj_kolaj/`.

## 1. Yapılan düzeltmeler

### Bütün bölümlere yayılan düzeltmeler
- **Kaza izleri metinle uyumlu (40 bölüm, 61 kaza).** Köpük → `Kopuk`, toprak ve çamur → `Camur`, su → `Su`, uyanma ve kaçma → `Ter`, kırılma → `Kirilma`, yem → `Yem`, krema → `Krema`, sigorta → `Sigorta`, hediye → `Hediye`.
  - Eskiden çoğu kazada başka bölümden kalma iz vardı (ör. S80'de 4 kaza `PatlakSimit`).
  - S74 saksı kazası artık saksıyı kırıyor.
- **Metin = sahne (30 bölüm, 101 metin).** Metinde adı geçen ama sahnede başka bir nesne olan her şey düzeltildi:
  - **Fincan kulesi** (S85, S93, S96, S105, S110, S117, S120): "pasta, reçel kavanozu, dondurma tepsisi, hatıra kavanozu, kurabiye kulesi" yerine fincan kulesi ya da hatıra fincanları.
  - **Balonlu sepet** (S74 "ışıklı balon", S112 "süs feneri").
  - **Şişme minder** (S102 "simit").
  - **Vana** (S81, S88, S101, S111, S118, S119, S120): duvardaki valf için "musluğu aç" değil "vanayı aç".
  - **Fener** (S113 "yıldızlı gece lambası"), pencere kolu (S113 "balkon kapısı").
  - **Tekne** (S119 "denizaltı").
  - **Sürpriz kutusu** (S92 yaylı palyaço kutuları "hediye kutusu" değil).
  - **Duvar saati** (S106 "guguklu saat").
  - **Çiçek** (S62 lale yerine; saksıdaki çiçekler lale değil).
  - **Kurabiye** (S54 "poğaça", S59 "şeker", S105 "elmalı turta"; sahnede kurabiye tepsisi ve kurabiye kutusu var).
  - **Deterjan** (S51 "raftaki köpük bombası": sahnede raf da bomba da yoktu).
  - **Diğerleri:**
    - S53: hortum yok, kaza sebile çevrildi.
    - S64: kedi ve hortum yok.
    - S65: kedi yok.
    - S79: disko yerine parti ışığı, yıldız küresi yerine kar küresi.
    - S85: sehpa yerine masa; pasta kreması yok.
    - S90: meyve yerine yazlık hazineleri, güverte yerine veranda.
    - S103: kâğıt uçak.
    - S104: güneş kremi yerine ıslak kum.
    - S108: kum tepecikleri.
    - S109: süs havuzu yok, kuş banyosu.
    - S112: çit yok, kum.
    - S115: "elektrik kesik" ama lamba yanıyordu; artık "zifiri karanlık".
- **Kum tepeciği artık kazılıyor (kum tepecikli bütün dedektör bölümleri: S83, S88, S104, S108, S112, S116, S120…).**
  - Tepecik tek dokunuşla açılmıyor, **3 dokunuşla** açılıyor. Her dokunuşta kum savrulur, yığın alçalır, kürek sesi gelir ve telefon hafifçe titrer.
  - Yanlış tepecik cezası yalnız son dokunuşta (`DedektorNokta.kazmaSayisi`).
  - Yastık ve palyaço kutusu tek dokunuşta kalıyor.

### Bölüm bölüm
| Bölüm | Bulgu | Yapılan |
|---|---|---|
| S50 | Balon üst banda giriyordu | Balon bant sınırında "kaçtı" sayılıyor, bant içine dokunuş düğmeye gidiyor (dün gece: `0f91fc49`). Kaza izi `Kirilma`. |
| S58 | Yemlik yerdeydi, "saksılara tırmanacak" anlamsızdı | Yemlik **korkulukta** (S45'teki açık yemlik). Görev: "Korkuluktaki kuş yemliğine…" |
| S64 | Makasla ip kesiliyordu ama çarşaf ipte kalıyordu | İp kesilince çarşaf mandallardan kurtulup **yere düşüyor** (`B4_Carsaf`; hafif titreşim, savrulma). |
| S69 | Bantlanınca kaza yine "kavanozu açtı" diyordu, bandın yeri söylenmiyordu | Bant sonrası yeni kaza: "Bantlı kapakla boğuşamadı, kavanozu yere çaldı". İpucu: "Dolabın içindeki koli bandını…". Bant **dolapta kaldı**; GDD A3b kararı: bant çekmecede bulunur. |
| S71 | Kova sandığa kalktıktan sonra kaza hâlâ "boya kovası devrildi" diyordu | Yeni kaza: "açık kapaktan çatıya çıktı, kiremitlerde geziniyor". |
| S78 | Ayna silinince kaza aynı kalıyordu | Yeni kaza: "Ayna temiz ama macunu lavaboya sıktı". |
| S86 | "Leğen" 19 cm'lik susuz oyuncak kovaydı | Yerine **sulu şişme havuz**; tekne suda. Metinler "havuz". |
| S97 | Kaktüs çiçekli saksıydı | Yeni taşınır **kaktüs saksısı** `D3_KaktusSaksi`: projedeki Kaktus modeli, saksı fiziği; Addressables'a eklendi. |
| S102 | Elektrikli pompa susunca kaza hâlâ "dev havuz patladı" diyordu | Ara adım kazası: "Havuzu ağzıyla şişirmeye uğraştı: nefesi kesildi". |
| S107 | Çarşaf havadaydı (0,46 m, ip yok) | Çarşaf **çamaşır ipinde** (S64'teki ip). |
| S118 | Veranda kapısının kilidi tırmanmayı durdurmuyordu, kavanoz yoktu, radyo ocağın üstündeydi | Kilit **kurabiye dolabının kapağında**, dolabın üstünde kurabiye kavanozu, radyo masada. Metinler "dolabın anahtarı". |
| S120 | Kilit evin arka kapısındaydı ama çocuk bahçe (kumsal) kapısından kaçıyordu | Kilit **kumsal kapısında**; ipucu "kumsal kapısının kilidine tak". |

### Yeni model ve prefab (sabah onayı için)
- **`D3_KaktusSaksi`** (S97). Projedeki Kaktus modeli taşınır saksı olarak kullanıldı; Blender'da yeni model yapılmadı.
  - Yakın görüntü: `C:\Users\User\Desktop\development\MischiefAtHome_Derleme\Kontrol\model_D3_KaktusSaksi.png`
  - Oyun içi: `Kontrol\SS97_kaktus.png`
- Bu gece Blender'da yeni model yapılmadı.

### Görüntüler (oyun kamerası ve yakın plan, `MischiefAtHome_Derleme\Kontrol\`)
- `SS50_balon.png`, `SS49_makara.png` (dün gece)
- `SS58_oyun.png` (korkuluktaki yemlik)
- `SS64_carsaf.png` (ip kesildi, çarşaf indi)
- `SS86_yakin.png` (havuzdaki tekne)
- `SS97_kaktus.png`
- `SS107_yakin.png` (çamaşır ipi)
- `SS118_yakin.png`, `SS118_yakin3.png` (dolap kilidi, kavanoz)
- `SS120_yakin.png` (kumsal kapısı kilidi)

## 2. Regresyon (1–120)
- `SeviyeTest.Regresyon(1,120)`: **120/120 GEÇTİ**. İpucu denetimi 0 hata, dokunuş denetimi 0 hata. Rapor: `MischiefAtHome_Derleme/Kontrol/regresyon.txt`.
- Derleme 0 hata. Seviye verileri (asset) ile `SeviyeMetinleri/*.json` aynı. Çeviri tablosunda İngilizcesi eksik metin yok.
- Kayıt defteri testten önceki hâline döndürüldü; kullanıcının ilerlemesi korundu.
- **Dikkat:** kayıtta S50 3 yıldızla bitmiş ve S51 açık görünüyor (`kayit.acik`=50). Oyna düğmesi bu yüzden **Seviye 51**'i açıyor; aynı kayıt bu görevlerden önce de böyleydi. İlerleme bozulmasın diye kayda dokunmadım. S50 Bölümler ekranından açılıyor. Oyna'nın 50'yi açması isteniyorsa S50 yıldızı silinebilir.

## 3. Sabah kararını bekleyenler (önerimle)
1. **Fincan kulesi çok tekrar ediyor** (S85, S93, S96, S99, S105, S110, S112, S117, S120).
   - S93 ile S105 neredeyse aynı: kule + vantilatörle kurabiye kokusu. S95 ile S117 neredeyse aynı: delil karartma + kule + süpürge + yüz silme. S55 de S95'e benziyor.
   - Bu gece yalnız metinleri sahneye uydurdum.
   - Öneri: denge penceresi aynı kalsın, kule görünümü bölüme göre değişsin. Blender'da üç katlı pasta (S110), reçel kavanozu kulesi (S105) ve dondurma kâsesi tepsisi (S117) yapılabilir. Böylece hem metin eski hâline döner hem de tekrar hissi azalır.
2. **S90 bonusu S12'nin kopyası** (sepetle yakalama). S50'deki balon remiksi burada da kullanılabilir ya da yeni bir dönüşüm seçilebilir (ör. rüzgârla kayan oyuncak). Hangisi?
3. **Anahtar zincirlerinde ara adımlar** (S100–S120 arası çoğu bölüm): kumbara → anahtar → kilit adımlarında çocuğun hedefi ve kazası değişmiyor, yalnız plan yazısı değişiyor.
   - Öneri: ara adımda çocuk koşmaya başlasın (`kosar`) ya da kısa bir tepki versin (durup bakar, sabırsızlanır).
   - Bu zorluğu değiştireceği için onayını bekliyorum.
4. **Geri bildirimi olmayan eylemler:**
   - S52: radyo baştan sessiz, fiş çekilince değişmiyor.
   - S56: fiş çekilince görünür bir şey olmuyor.
   - S87: ışık kapanınca oda değişmiyor.
   - Her birine küçük bir kod eki gerekiyor (radyo cızırtısının kesilmesi, zımparanın durması, oda ışığının sönmesi).
5. **S71 çatı kapağı tek dokunuşla kapanıyor.** Kapağı parmakla aşağı çekip sürgüleme (ElIş/VanaKolu kalıbı) önerilir.
6. **S82 limonata:** sahnede kurdele yok, kesmek de bir şeyi değiştirmiyor; sebilin rengi portakal, metin limonata diyor. Öneri: sebilin musluğuna görünür bir kurdele koyup kesilince dolumun açılması, sebili sarı (limonata) yapmak.
7. **S60:** çocuğun ilk hedefi priz; metin ütü masası diyor. Ütü masasına etkileşim eklenmeli.
8. **S80 final:** yatak planı minderi hedefliyor, buharlı ayna adımı etkisiz. Bölümün akışı yeniden gözden geçirilmeli.
9. **S101:** ördek lavabo ayağının içinde; küvetin kendi musluğu varken duvar valfi kullanılıyor.
10. **S112:** tekne yüzmüyor, yerde kayıyor.
11. **S113:** fener yerine projeksiyon saati (tavana yıldız) daha güzel olurdu. Bu gece metni fenere uydurdum. Saate geçelim mi?
12. **S116:** ışıklı robota pil gerekiyor (`durum=pilli`) ama metin bunu söylemiyor.
13. **Kadraj:** test görüntülerinde kamera çocuğa yakın açılıyor. Çok sayıda nesne açılış kadrajının dışında kalıyor:
    - Üst bantta: S57 makas, S62 saksı ve rüzgâr çanı, S70 robot, S71 yumak, S73 müzik kutusu, S74 sepet, S84 radyo.
    - Alt kenarda: S53 fırıldak, S96 top, S102 gözlük, S105 elma, S110 bardak.
    - Kamerayı kaydırınca görünüyorlarsa sorun yok. Görünmüyorsa nesneler içeri alınır; oyunda kontrol eder misin?

## 4. Çeviri ve Rehber
- Değişen ve yeni metinlerin hepsinin tr ve en metni hazır.
- 9 dil `Gece_Yapilacaklar.md`'ye yazıldı (5 madde).
- Esc Rehberi için not: tepecik artık birkaç dokunuşta kazılıyor.

## 5. İkinci tur (2026-12-28 gecesi): sabah kararları uygulandı

### Madde madde
1. **Fincan kulesi tekrarı:** Blender'da üç yeni denge modeli yapıldı. Denge penceresi aynı kaldı; pencerenin keçe çizimi ve başlığı da modele göre değişiyor.
   - S105 reçel kavanozu kulesi `D3_ReceKavanozKulesi` (2568 üçgen)
   - S110 üç katlı pasta `D3_UcKatPasta` (2412 üçgen)
   - S117 dondurma tepsisi `D3_DondurmaTepsisi` (2522 üçgen)
   - Üç bölümün metinleri, niyet ve görev simgeleri yeni modele göre yazıldı. Kalan fincan kulesi bölümleri (S112 dahil) "fincan" diyor.
   - Görseller: `Araclar/Blender/dunya3/onizleme/D3_UcKatPasta.png`, `D3_ReceKavanozKulesi.png`, `D3_DondurmaTepsisi.png`. Oyun içi görüntü: `Kontrol/G2_110_pasta.png`, `G2_110_popup.png`, `G2_117_tepsi.png`.
2. **S90 rüzgâr remiksi:** bahçeden esinti geliyor. Reçel, bardak ve kurabiye atılmadan önce pencere yanındaki rüzgâr çanı çınlayıp sallanıyor. Rüzgâr çizgileri (vantilatörün ortak `RuzgarCizgileri` kodu) ve yapraklar sağdan sola geçiyor, uğultu kabarıyor. Oyuncak uçarken sola savruluyor, iniş gölgesi de kayıyor. İlk iki atış sakin.
   - S50 balonundan farkı: orada oyuncak yükseliyor ve balon patlatılıyor. Burada oyuncu işareti okuyup sepeti savrulma yönüne önden taşıyor.
   - Görüntü: `Kontrol/G2_90_ruzgar.png`.
3. **Anahtar zinciri ara adımları (S100–S120):** hedefi değişmeyen ara adımda çocuk ilk kez durup şaşırıyor ("?"). Zincir uzarsa sabırsızlanıyor: "!" balonu, surat asma, iki ayak vuruşu ve "ıh-ıh" sesi (`Cocuk.Sabirsiz`).
   - 24 ara adıma o adıma özgü kaza metni yazıldı; zorluk ve hedef değişmedi.
   - Başarı adımında çocuk şaşırmıyor (uykuya dalma "?" ile bozulmasın).
4. **Geri bildirim:**
   - S52: radyo baştan cızırtılı, 3B müzik çalıyor. Fiş çekilince ya da şalter inince susuyor.
   - S56: yeni model `D2_ZimparaMakinesi` (1460 üçgen) tezgâhta vızıldıyor, titriyor ve talaş saçıyor. Fiş çekilince duruyor. Görsel: `Araclar/Blender/dunya2/onizleme/D2_ZimparaMakinesi.png`, oyunda `Kontrol/G2_56_zimpara.png`.
   - S87: ışık kapanınca salonun ortam ve güneş ışığı yumuşakça kararıyor (`Kontrol/G2_87_once.png` → `G2_87_sonra.png`).
5. **S71 çatı kapağı:** kapak parmakla aşağı çekiliyor. Menteşe başta sert; kapak yarıda bırakılırsa geri yaylanıyor, oturunca "tok" sesi geliyor. Ardından sürgü sağa kaydırılıyor ve "SÜRGÜLENDİ!" yazıyor (`Kontrol/G2_71_popup.png`). Açık kapak başlık yazısına biniyordu; düzen aşağı alındı.
6. **S82:** sarı limonata sebili (`D3_LimonataSebili`), musluğa bağlı görünür bir kurdele var. Kurdele kesilmeden dolum açılmıyor; kesilince parçaları düşüyor (`Kontrol/G2_82_sebil.png`).
7. **S60:** çocuğun ilk hedefi ütü masasındaki ütü. Ütü buhar üflüyor, dokununca sarsılıyor; fiş çekilince duruyor.
8. **S80 finali:** akış her adımda hedefi değiştirecek biçimde yeniden kuruldu: valiz → balkon kapısının kilidi → baba yatağında zıplama → şişen minder → lavanta ve vantilatörle minderde uyku.
   - Etkisiz buğulu cam adımı kaldırıldı. Minder adımının kendi kazası var.
   - Uçtan uca denendi, bitiş ekranı geldi (`Kontrol/G2_80_son.png`).
9. **S101:** duvar vanası kaldırıldı. Küvetin kendi musluğu kollu vana el işiyle açılıyor ve sudan damlalar akıyor. S111 de aynı. Ördek lavabo ayağından çıkarıldı; küvet suyu artık elips, küvetin yuvarlak uçlarından taşmıyor (`Kontrol/G2_101_kuvet.png`).
10. **S112:** tekne su dolu şişme havuzda hafifçe salınıyor (`YuzenOyuncak`). Telsiz kanalı tutunca sekiz çiziyor. Havuz suyu yuvarlak, duvardan taşmıyor (`Kontrol/G2_112_havuz.png`).
11. **S113:** fener yerine tavana yıldız yansıtan projeksiyon saati var; pil saate takılıyor. Metinler yenilendi.
12. **S116:** görev, plan ve ipucu robotun pilinin bitik olduğunu söylüyor. Fenerin yanındaki pil robota takılınca robotun ışıkları yanıyor ve robot yürüyor.
13. **Kadraj:** `KadrajDenetimi` artık açılışta görünmeyen her nesne için kameranın kaydırma sınırlarını tarıyor (merkezYaw ± yawAralik, pitchAralik; 3° adım). Gerekirse KAM 2'ye de geçip orada tarıyor.
    - 1–120 sonucu: 943 nesne açılışta tam görünmüyor ama kaydırınca görünüyor.
    - Tam sığmayan yalnız üç büyük nesne var; üçü de kısmen görünüyor ve dokunulabiliyor: S28 yatak kenarı %62, S36 baba %89, S64 kamp çadırı %56 (kameranın dibinde).
    - Bu turda örtülen ve açığa alınan eşyalar: S117 iki kırıntı tepsinin arkasındaydı. S118 kupa radyonun arkasındaydı; radyoyu ilk turda ben taşımıştım. S80 pil yatağın arkasındaydı.
    - Rapor: `Kontrol/kadraj_denetimi.txt`; görüntüler `Kontrol/kadraj/S001…S120.png`, erişilemeyenler `S028_yatakKenari.png`, `S036_baba.png`, `S064_kampCadir.png`.

### Yeni ortak sistemler
- `FisliCihaz` (zımpara ve ütü), `B2_Radyo` başlangıç durumu ("calar=1").
- `MuslukKurdelesi`, `YuzenOyuncak`, `SismeEsya` "dolu=1" (havuz suyu), `Canak3B.saydam`.
- `KecePopUp` CatiKapagi el işi ve kule görünümü ("kule=").
- `SepetYakala` rüzgârlı atış ("ruzgarli=", "can=") ve `Cocuk.Sabirsiz`.
- Modeller ve kurulum: `SahneKurucu.Gece2.cs` (Yaramaz → Entegrasyon → Gece denetimi 2 prefablarını kur).

### Regresyon ve son durum
- `SeviyeTest.Regresyon(1,120)`: **120/120 GEÇTİ**. İpucu denetimi 0 hata, dokunuş denetimi 0 hata. Rapor: `Kontrol/regresyon.txt`.
  - Dört bölümde konsola PrimeTween "OnComplete callback was ignored" uyarısı düştü: S46 (6), S59, S74 ve S117 (birer). Test bölümü hızla kapatırken bekleyen tween'in hedefi yok oluyor; oyunu etkilemiyor ve bu turda değişen kodla ilgisi yok.
- Derleme 0 hata. Seviye verileri (asset) ile `SeviyeMetinleri/*.json` aynı. Çeviri tablosunda İngilizcesi eksik metin yok (2144 anahtar). 9 dil ve Rehber notları `Gece_Yapilacaklar.md`'ye 5 madde olarak yazıldı.
- Kayıt defteri testten önceki hâline birebir döndü (son20 ile fark yok).
- Unity hazır: Play kapalı, Oyun_EvKamerasi kirli değil, tek kamera, iOS, konsol temiz.
- **Oyunda bakılacaklar:**
  - S90: esinti işaretinin okunurluğu ve savrulma payı (0,55–0,75 m).
  - S71: çatı kapağını çekme hissi.
  - S80: final akışı.
  - S52, S56, S60: cihaz sesleri.
  - S87: karanlık oranı.
  - S105, S110, S117: yeni modellerin boyu.
