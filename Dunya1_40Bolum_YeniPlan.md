# Mischief at Home — Dünya 1 (40 Seviye) Sıfırdan Yeni Master Tasarım Planı

> **Amaç:** Mağazadan oyunu ilk kez indiren oyuncuyu **ilk 3 dakikada** şaşırtıp bağlamak ("sadece eşyaları yükseğe koyma oyunu" algısını tamamen yok etmek), seçilen **9 vurucu yeni mekaniği** mevcut güçlü bulmacalarla harmanlayarak 40. seviyedeki Büyük Final'e kadar yüksek tutunma (Retention) sağlamak.  
> **Not:** `Mekanik_Havuzu.md` içindeki kalan **18 yeni mekanik** yayın sonrası **Dünya 2–4** güncellemeleri için kasada saklanmıştır.

---

## 1. Mimari İlkeler ve Dünya 1'e Seçilen 9 Vurucu Yeni Mekanik

### 1.1 Kusursuz Akış Kuralları (Sıfır Taviz)
1. **İlk 5 Seviye Kuralı:** İlk 5 seviyede hiçbir çözüm fiili arka arkaya tekrar etmez. *"Eşyayı tut ve yüksek rafa koy"* ana çözümü ilk 10 seviyede **yalnızca Seviye 1'de** kullanılır.
2. **Görsel Zafer Anı (Payoff):** Oyuncu hiç kaza yapmadan tek denemede kazansa bile, başarı anında izlediği animasyon en az kazalar kadar eğlenceli bir "mini çizgi film şovu" olmak zorundadır (balonlarla tavana uçan sepet, dans eden çocuk, robot süpürgeye binen kedi, TV'ye koşma).
3. **Oda Kuralı:** Hiçbir oda arka arkaya gelmez (`Oda[n] != Oda[n-1]`). Bir bölümde (8 seviye) aynı oda **en çok 3 kez** yer alır. Her gelişte yerleşim şekli (`A: Kare`, `B: L`, `C: Dar`, `D: Köşe`, `E: İki Oda`) ve renk teması (`T1–T8`) değişir.
4. **Harita Kancaları:**
   * **6 Yıldız (S2 sonu):** İlk Yıldız Sandığı açılışı.
   * **Seviye 12 ve Seviye 26:** İki **Altın Hediye Kutusu (Bonus)** haritanın iki yarısına dengeli yerleştirildi (+1 bedava ipucu + çift konfeti).
   * **Seviye 15:** İlk **Delilleri Karart!** özel panik modu.
   * **Seviye 18:** İlk **`● KAYIT ⏪ -4 sn`** kamera geri sarma sürprizi.
   * **Seviye 30:** **Ters Gün (Yeşil Kalpli Düğüm)** — çocuğa yardım etme modu.
   * **Seviye 33–40:** **Kızılötesi Gece Görüşü (`IR`)** ve karanlık fener bölümleri.

### 1.2 Dünya 1'e Dahil Edilen 9 Vurucu Mekanik (5 Hafif Ortak Sistemle)

| # | Seçilen Vurucu Mekanik | İlk Çıkış | Remiks / Tekrar | Ortak Unity Altyapısı |
|---|---|---|---|---|
| 1 | **Makasla Kesme & Koli Bandı Çekme** *(Keçe Pop-up)* | **S3** (Makas) | **S16F, S40F** (Bant) | `KecePopUp` (Çizgi takip + `Titresim`) |
| 2 | **Robot Süpürge Sürüşü** *(Dinamik Başparmak Joystick)* | **S6** | **S15** (Delilleri Karart!) | `RobotSupurge` (2B düzlem sürüş) |
| 3 | **Hava Akımı — Saç Kurutma Makinesi** *(Basılı Tut & Açı Ver)* | **S10** | **S26** (Bonus) | `AkisKonisi` (İtme/Uçurma modu) |
| 4 | **Sepetle Havada Yakalama** *("Kaleci" Refleksi)* | **S12** (Bonus) | — | `SepetYakala` (Tek eksen kaydırma) |
| 5 | **Delilleri Karart!** *(Kaza Sonrası 18 sn Panik Modu)* | **S15** | **S30** (Ters Gün kardeş) | `AnneSure` + `RobotSupurge` |
| 6 | **Kayıt Bandını Geri Sarma** *(`● KAYIT ⏪ -4 sn`)* | **S18** | **S40F** (Final) | `KayitGeriSar` (4 sn sabit ön-sahne) |
| 7 | **Kadran Çevirme & Taşırmadan Doldurma** *(Keçe Pop-up)* | **S21** (Kadran) | **S29, S37** (Sıvı dolum) | `KecePopUp` (Açısal & dolum barı) |
| 8 | **Bahçe Hortumu** *(Basınçlı Kavisli Su Nişanı)* | **S27** | — | `AkisKonisi` (Parabolik su + itme) |
| 9 | **Gürültü Barı & Gezdirilen Fener Çemberi** | **S35** (Fener) | **S36** (Gürültü), **S39** | `KaranlikOda` + `GurultuBari` |

---

## 2. 40 Seviyenin Tam Master Tablosu

### Bölüm 1 · Günaydın (Seviye 1–8) — *İlk Oturum Kancası*

| # | Oda · Şekil · Tema | Çocuğun Planı (Görünür Adımlar) | Çözüm · Gizli / Bedelli Yol | Ana Mekanik | Z |
|---|---|---|---|---|---|
| **1** | Salon A · T1 | Elinde papatyalarla masadaki seramik vazoya yürür, iki eliyle kaldırır → kayar, kırılır | Vazoyu yüksek rafa / kapalı dolaba kaldır *(el öğreticisi)*. **Gizli:** Kırmızı plastik bardağı ver → papatyaları bardağın içine koyup alkışlar | **YENİ:** Sürükle & Kaldır | 1 |
| **2** | Çocuk Odası A · T2 | Halıdaki kediye parmak ucunda sokulur, kuyruğuna uzanır | Yumağı kedi kulesi tepesine koy → kedi iki sıçrayışta tepeye çıkar. **Gizli:** Yastık altı anahtar → sandıktaki ipli fareyi çocuğa ver *(6 yıldız sandığı!)* | **YENİ:** Hayvanı Yönlendir | 2 |
| **3** | Mutfak A · T4 | Masadaki şeker sepetine koşar (sepete 3 helyum balonu bağlıdır, kurdeleyle masa ayağına tutturulmuştur) | Tezgâhtaki **makasa** dokun → **Keçe Pop-up** açılır: kurdeleyi kesikli çizgiden *kırt-kırt* kes → balonlar sepeti tavana uçurur! **Gizli:** Çekmecedeki elmayı ver | **YENİ:** Makas Pop-up + Balon Fiziği | 2 |
| **4** | Salon B (L) · T3 | Kablolu sabit abajurun şapkasını söküp kafasına kask yapmaya yürür *(lamba rafa kalkmaz!)* | Minder altındaki pili kumandaya tak ("Tak!"), kumandaya dokun → TV açılır, çizgi filme koşar. **Gizli:** Kiler önündeki kovayı ver ("Şapkam bu!") | **YENİ:** Birleştir & Çalıştır (Pil+TV) | 3 |
| **5** | Banyo A · T6 | Lavabodaki ıslak sabunu alıp fayansa sürterek kaymaya hazırlanır | Dolap üstündeki **radyoya** dokun → müzik ve nota dalgaları çıkar, sabunu bırakıp paspasta 3 sn döne döne **dans eder!** **Gizli:** Sepetteki yün çorapları ver | **YENİ:** Sesle Çek & Dans Şovu | 2 |
| **6** | Mutfak B (Ada) · T5 | Yere dökülmüş 3 un/şeker yığınına yuvarlanmaya koşar | Köşedeki **robot süpürgeye** dokun → **Dinamik Joystick** ile sürüp çocuk varmadan yığınları *hüüüp!* süpür! **Gizli:** Süpürgeyi kedinin yanından geçir → kedi üstüne biner ("Kaptan Kedi!") | **YENİ:** Robot Süpürge Sürüşü | 3 |
| **7** | Koridor A · T5 | Annenin kırmızı rujuyla duvara güneş çizmeye yürür | Resim defterini duvara as / ver → kâğıda çizer *(Bedelli: ruj biter, Temiz ev yıldızında ruj rozeti)*. **Tam 3 Yıldız:** Boya kalemini de verip ruju takasla kurtar | **YENİ:** Yüzey Ver + Takas & Bedel | 3 |
| **8F** | Salon B (Ters-L) · T5 | Elinde çatalla önce sağ prize, o kapanınca bölme ardındaki sol prize koşar | Minder altı anahtar → kilitli çekmece → priz kapaklarını doğru sırayla tak. *Bedelli:* Sigorta şalteri (ev kararır). **Gizli:** Tencereyi ver → çatalla aşçılık oynar | **FİNAL:** Kilit + Sıralı Koruma | 5 |

### Bölüm 2 · Öğle Telaşı (Seviye 9–16) — *Aletler, Fizik ve İlk Panik Modu*

| # | Oda · Şekil · Tema | Çocuğun Planı (Görünür Adımlar) | Çözüm · Gizli / Bedelli Yol | Ana Mekanik | Z |
|---|---|---|---|---|---|
| **9** | Bahçe A · T8 Bahar | Temiz başlar; çamura zıplayıp çamurlu ayakla evdeki halıya koşacak | Havlu altındaki musluk kolunu tak → fıskiye döner, temiz suda oynar; eve koşarken paspası kapı önüne ser. **Gizli:** Islak çocuğa havluyu ver | **YENİ:** Kaynağı Aç / Ortam Değiştir | 4 |
| **10** | Banyo C (Dar) · T6 | Lavabodaki tıraş köpüğünü sıkmaya yürür | Prizdeki **saç kurutma makinesine** basılı tutup açı ver → küvet kenarındaki baloncuk halkasından odaya baloncuk bulutu üfle, çocuk kovalasın! *(Alternatif: çubuk+şişe birleştirip ver)* | **YENİ:** Hava Akımı (Saç Kurutma) | 4 |
| **11** | Mutfak B (L+Ada) · T4 | Ocak düğmelerini çevirmeye yürür | Sepetteki **kurmalı arabaya** 3 kez dokunup kur, burnunu **ocaktan uzağa** çevirip sal → çocuk peşinden koşup yakalar! *(Ocağa yollarsan kaza)* | **YENİ:** Kurmalı Araba (Yönlü Yem) | 4 |
| **12** | Çocuk Odası A · T2 | **ALTIN BONUS #1:** Yatağın üstünden 5 eşyayı (yastık, kumbara, lamba, küp, peluş) sırayla havaya fırlatır! | Yerdeki **hasır sepeti** parmakla sağa-sola kaydırarak kırılgan eşyaları yere çarpmadan havada yakala! *(+1 Bedava İpucu + Çift Konfeti!)* | **YENİ (BONUS):** Sepetle Yakalama | 3 |
| **13** | Koridor B (L) · T3 | Aralık dış kapıdan apartman sahanlığına kaçacak | Mamayı kedi kabına dök, kabı kapı önüne çek → kedi yerken çocuk sevmeye çöker, anne kapıyı kapatır. **Gizli:** Paspastaki kargo paketini ver → oturup açar | **YENİ:** Hayvanı Besle → Yol Kes | 5 |
| **14** | Çocuk Odası B (L) · T5 | Masadaki doğum günü hediyesini erken açmaya yürür | Hediyeyi sakla; çocuk 3 yeri sırayla arar (yatak kenarı → oyuncak sepeti → kule dibi). Çamaşır sepetine / kapalı dolaba sakla, bulamasın! **Gizli:** Boş kutuya küp koyup sahte hediye ver | **YENİ:** Sakla ve Ara | 5 |
| **15** | Salon A · T1 | **ÖZEL MOD — DELİLLERİ KARART! (18 sn):** Kurabiye kavanozu *çoktan kırılmış*, halı kırıntı dolu, çocuğun ağzı çikolata; anne kapıya yaklaşıyor! | **Robot süpürgeyi** dinamik joystick ile sürüp halıdaki kırıntıları temizle + masadaki **peçeteyi** çocuğa ver (ağzını silip masumca oturur). Anne girince ev pırıl pırıl! | **YENİ (ÖZEL):** Delilleri Karart! | 5 |
| **16F** | Mutfak A · T1 | 3 plan: 1) Tabureyi kucaklayıp tezgâha taşır, una tırmanır → 2) Kurabiye kutusunu açmaya gider → 3) Ocak düğmeleri | 1) Tabureyi kaldır (veya tırmanırken unu kaçır) → 2) Koli bandına dokun, **Keçe Pop-up** ile kurabiye kutusunu boydan boya **bantla** → 3) Kurmalı arabayla ocaktan uzaklaştır. **Gizli:** Kar küresi | **FİNAL:** Görünür Tırmanma + Bant + Araba | 6 |

### Bölüm 3 · Misafir Geliyor (Seviye 17–24) — *Kamera Geri Sarma, Gözlem ve Yanıltmaca*

| # | Oda · Şekil · Tema | Çocuğun Planı (Görünür Adımlar) | Çözüm · Gizli / Bedelli Yol | Ana Mekanik | Z |
|---|---|---|---|---|---|
| **17** | Salon D (Köşe) · T2 | Üstünde vazo ve tepsi duran masa örtüsünü hızla çekip sihirbazlık yapacak | Çocuk çekmeden önce tepsiyi ve vazoyu masadan kaldır → boş masada örtüyü şovla çeker ve alkış alır! **Gizli:** Dolaptaki sihirbaz şapkasını ver | **YENİ:** Önce Sen Hazırla | 4 |
| **18** | Koridor E · T3 | Pijamayla dış kapıdan kaçacak ama kapının **anahtarı kayıp!** | Kamera ekranındaki **`● KAYIT ⏪ -4 sn`** şeridini geriye sar → 4 sn önce kedinin anahtarı portmantodaki çizmenin içine düşürdüğünü izle! Çizmeden anahtarı al, kapıyı kilitle, anahtarı yüksek askıya as | **YENİ:** Kayıt Bandını Geri Sarma | 5 |
| **19** | Mutfak C (Galeri) · T5 | Düşünce balonunda "elma suyu" var ama yeşil bulaşık deterjanına yürür *(yaklaşınca balon deterjana döner!)* | Buzdolabı üstündeki gerçek elma suyunu ver + açık temizlik dolabının kapağını kapat (yoksa iksir yapmaya döner). **Gizli:** Tencereyi ver | **YENİ:** Yanıltıcı Balon + Takas | 6 |
| **20** | Salon B (L) · T3 | Büyük yem kutusunu akvaryuma boca edecek | Haftalık yemliği kapağa koy; duvardaki çizelgeden bugünün tiksiz rengini bulup o bölmeyi aç. **Gizli:** Akvaryum ışığını söndür | **YENİ:** Gözlem / Renk Kodu | 5 |
| **21** | Banyo D (Köşe) · T6 | Babanın kırmızı kazağını beyazlarla dolu açık çamaşır makinesine atıp çalıştıracak | Kapağı kapat, makine paneline dokun → **Keçe Yakın-Plan Kadran Penceresi**'nde kadranı `Çocuk Kilidi 🔒` ayarına çevir (veya su vanasını kapat). **Gizli:** Boş karton kutuyu ver (uzay gemisi yapar) | **YENİ:** Kadran Çevirme Pop-up | 6 |
| **22** | Koridor A · T4 | Yalınayak kapıya koşuyor | Duvardaki aile resminden kedili terliğin çocuğun olduğunu bulup çekmeceden ver (diğer terlikleri fırlatıp reddeder) | Gözlem + Otomatik Ret (Remiks) | 5 |
| **23** | Salon E (İki Oda) · T1 | Yemek köşesindeki misafir pastasına parmak daldıracak; **Anne 25 sn sonra kapıda!** | Pastayı kapaklı dolaba sakla (çocuk 3 yeri ararken süre dolar ve anne gelir) ya da elmayı verip koltukta oyala *(kurabiye tuzak: iştah açar!)* | Anne Geliyor Sayacı + Sakla (Remiks) | 6 |
| **24F** | Koridor B (L) · T5 | Zil çaldı! Yalınayak ve elinde rujla kapıyı açmaya koşuyor | 1) Kedili terliği giydir → 2) Defteri duvara as (kâğıda "Hoş geldiniz" çizer) → 3) Kapıyı açmadan **interkoma** bas (telsizden konuşmaya koşar!) | **FİNAL:** Gözlem + Yüzey + Ses Yemi | 7 |

### Bölüm 4 · Bahçe Günü (Seviye 25–32) — *Basınçlı Hortum, Domino ve Ters Gün*

| # | Oda · Şekil · Tema | Çocuğun Planı (Görünür Adımlar) | Çözüm · Gizli / Bedelli Yol | Ana Mekanik | Z |
|---|---|---|---|---|---|
| **25** | Bahçe A · T8 Bahar | Kürekle annenin papatya tarhını kazmaya gidiyor | Kum havuzunun brandasını aç, kovayı kuma koy → çiçekler yerine kum kalesi kazar! **Gizli:** Plaj topunu ver | **YENİ:** Güvenli Versiyonunu Kur | 5 |
| **26** | Banyo C (Dar) · T6 | **ALTIN BONUS #2:** Kediyi dolu küvette yıkamaya çalışıyor | Üç yoldan biri yeter: **kurmalı arabayı** sür (kedi kovalar), **saç kurutma makinesiyle** baloncuk uçur ya da **lastik ördeği** küvete at! *(+1 Bedava İpucu!)* | **BONUS:** Alet & Oyuncak Remiksi | 4 |
| **27** | Bahçe C (Ön) · T8 Yaz | Çatı oluğunda/dalda takılı topunu almak için devrilecek saksı kulesine tırmanmaya yürür | Yerdeki **bahçe hortumuna** basılı tutup parmakla kavisli su nişanı al: tazyikli suyla topu daldan düşür ve çamuru yıkayıp çocuğun önüne yuvarla! *(Suyu açık kapıdan içeri tutarsan kaza!)* | **YENİ:** Bahçe Hortumu (Su Nişanı) | 6 |
| **28** | Çocuk Odası B (L) · T2 | Gardırop tepesinde sıkışmış uçurtmaya kitaplık raflarına basarak tırmanır | Sepetteki küçük topu kitaplık üstündeki rampaya bırak → top yuvarlanır → 5 kitap domino gibi devrilir → uçurtma süzülüp çocuğun önüne iner! | **YENİ:** Domino / Zincirleme Tepki | 6 |
| **29** | Mutfak D (Köşe) · T4 | Tezgâhtaki dev meyve suyu sebiliyle minik bardağını doldurmaya çalışır (mutfağı sel götürecek!) | Bardağı sebile koyup dokun → **Keçe Yakın-Plan "Taşırmadan Doldur" Penceresi**: musluğa basılı tutup tam yeşil çizgide bırak ve bardağı çocuğa ver! **Gizli:** Kedi mamasını kaba dök | **YENİ:** Taşırmadan Doldurma Pop-up | 6 |
| **30** | Salon A · T5 | **TERS GÜN (Yeşil Kalp):** Anneye resim yapmış ama mavi boyalı ayaklarıyla halıda iz bırakıyor; anne 20 sn'de kapıda! | Çocuğa yardım et: dolaptaki **havluyu** ver (ayaklarını siler, yeni iz bırakmaz) + **küçük kilimi** halıdaki mavi izlerin üstüne ser. Anne gelince resmi görüp sarılır! | **YENİ (TERS GÜN):** İzleri Ört & Yardım | 5 |
| **31** | Koridor A · T4 | Oyuncak sulama kabıyla babanın ayakkabılarını "büyüsünler" diye sulamaya yürür | Raftaki gerçek çiçek saksısını indirip yoluna koy → çiçeği sular! **Gizli:** Kedinin boş su kabını koy | Güvenli Hedef Koy (Remiks) | 5 |
| **32F** | Bahçe C + Hol · Yağmur | Yağmur başladı! 1) İpteki çarşafı pelerin yapacak → 2) Çamurlu ayakla hole koşar → 3) Yağmurdaki kediyi çamura kovalar | 1) Çarşafı sepete topla → 2) Paspası eşiğe ser → 3) Yumağı sıcak hole at (kamera çocuğu bahçeden hole izler!) | **FİNAL:** İki Oda Kamera Takibi | 8 |

### Bölüm 5 · Uyku Vakti (Seviye 33–40) — *Gece Görüşü, Gürültü Barı, Fener ve Büyük Final*

| # | Oda · Şekil · Tema | Çocuğun Planı (Görünür Adımlar) | Çözüm · Gizli / Bedelli Yol | Ana Mekanik | Z |
|---|---|---|---|---|---|
| **33** | Çocuk Odası A · T7 Gece | Kamera **IR Gece Görüşüne** geçer! Yataktan halıdaki 3 küp adasına "Yerler lav!" diye atlayacak | Üç küpü hasır sepete topla → ada kalmayınca esneyip yatağına yatar | **YENİ:** Gece Görüşü + Topla | 5 |
| **34** | Salon B (L) · T7 Gece | "Saat daha 7!" diye TV karşısına gider | Duvar saatini iki dokunuşla uyku çizelgesindeki `9 (Ay)` hizasına getir → esner *(pilli kumanda tuzak!)*. **Gizli:** Akvaryum ışığını kapat | Gözlem Tersi + Tuzak (Remiks) | 6 |
| **35** | Çocuk Odası C · Karanlık | **Zifiri Karanlık!** Korkmuş halde parmak ucunda kapıya yürür | Gece lambası ışığındaki yastığı kaldır, feneri yak ve **parmağınla karanlığı tarayarak** çocuğu aydınlatıp feneri ver! **Gizli:** Karanlıkta titreyen ses halkasından **Ayıcığı** bulup ver *(tek ayıcık çözümü!)* | **YENİ:** Gezdirilen Fener Çemberi | 6 |
| **36** | Salon E (İki Oda) · T7 | Kanepede **uyuyan babanın** üstünde **Gürültü Barı** var! Çocuk yerdeki gıcırtılı ördek ve lastik tavuğa basmaya gidiyor | Sert zemine eşya düşürmek barı doldurur! Önce sandık yanına yumuşak minder çek (ses yalıtımı), oyuncakları yavaşça sandığa koyup kapat. **Gizli:** Müzik kutusunu kurup ver (ninni barı düşürür!) | **YENİ:** Uyuyan Baba "Gürültü Barı" | 7 |
| **37** | Mutfak B (Ada) · T7 | Gece mutfağa sızmış, elinde çatalla adadaki **cam fanuslu pastaya** yürür | **Yol 1:** Termostan kupaya **Keçe Pop-up ile taşırmadan ılık süt doldur** ve çocuğa ver (süt bıyığıyla esneyip döner). **Yol 2:** Duvar düğmesinden mutfak ışığını söndür ("uyku vakti!") | Sıvı Dolum + Işık Uyku İşareti | 6 |
| **38** | Banyo D (Köşe) · T7 | Gece banyoda ördeği klozete atıp "denizaltı" yapacak, ardından küvet musluğuna koşacak | Önce klozet yanındaki ara vanayı kapat → küvete yönelince lavabo altındaki ana vanayı kapat. **Gizli:** Askıdaki yumuşak çocuk bornozunu/havlusunu ver → sarınıp esner | Çift Vana + Gece Atmosferi (Remiks) | 7 |
| **39** | Koridor B (L) · Karanlık | Elektrik kesik; karanlıkta el yordamıyla komşu ziline basmaya gidiyor | Gece lambası dibindeki pili fenere tak, feneri yakıp **parmağınla karanlık duvarları tarayarak** sigorta kutusunu bul, kapağı aç ve şalteri kaldır! **Gizli:** Yanan feneri çocuğa ver | Gezdirilen Fener + Kaynak (Remiks) | 8 |
| **40F** | Çocuk Odası A · T7 | **BÜYÜK FİNAL — 3 Plan:** 1) Kurabiye kutusu → 2) Pencereden bahçeye sarkma → 3) Karanlık firarı (Odada **tek pil** var!) | 1) Kutuyu kuleye kaldır (veya **koli bandıyla** bantla) → 2) **`● KAYIT ⏪ -4 sn`** sarıp anahtarın yerini gör, pencere kolunu kilitle → 3) Tek pili ya fenere takıp ver ya da **Gizli:** Duvar saatine takıp `9`a getir → `FinalKutlama`! | **BÜYÜK FİNAL:** Tüm Araçların Zirvesi | 9 |

---

## 3. İlk 10 Seviye — Sahne-Sahne Ayrıntılı Kurulum Tasarımı (FTUE Vitrini)

> [!IMPORTANT]
> İlk 10 seviye yeni oyuncunun oyuna âşık olduğu vitrindir. İlk kazada **1 kez bedava ipucu** verilir; Seviye 9 bitene kadar **hiç geçiş reklamı çıkmaz**; Seviye 2 bittiğinde (6 yıldız) **ilk Yıldız Sandığı** patlar.

### Seviye 1 — Çiçekler Vazoya (`Salon A · T1`)
* **Oyuncu Kancası:** 10 saniyede sıfır metinle sürüklemeyi öğretir; gizli çözümü bulan oyuncuyu gerçek bir görsel detayla (çiçeklerin bardağa girmesi) ödüllendirir.
* **Yerleşim:** Masa sağ önde `(0,9; 0; -0,6)` üstünde seramik `Vazo`; sağ duvarda yüksek `Raf` `(2,35; 1,4; 0,5)`; sağ önde `KapakliDolap` ve üstünde canlı kırmızı `PlastikBardak` (1,9x ölçek); arka duvarda kanepe ve tablo. *(TV ve kumanda sahnede yok).*
* **Başlangıç & Görünür Eylem:** Çocuk `(0,05; 0; 1,05)` elinde `PapatyaDemeti` ile başlar. İlk sürüklemeye kadar `SurukleOgretici` (vazodan rafa kayan el) gösterilir ve ağır çekim sayacı bekler.
* **Durum ve Geçişler (`istek: kap, cicek`):**
  * **Doğru:** `vazo` → `raf / yuksek / dolapKapali` = **Başarı** (çocuk rafa bakar, şaşırıp el sallar).
  * **Gizli (3. Yıldız):** `bardak` → `cocuk` = **Başarı** (`alir`: çocuk bardağı yere koyar, `PapatyaDemeti` bardağın içindeki `Tutamak` noktasına oturur, çocuk alkışlar!).
  * **Yanlış:** `vazo` → `yer / kanepe / alcak` = **Kaza** (kanepede trambolin olup uçar, yerde top gibi yuvarlanıp kırılır).
* **İpucu:** *"Vazoyu duvardaki yüksek rafa kaldır."*

### Seviye 2 — Kedinin Kuyruğu (`Çocuk Odası A · T2`)
* **Oyuncu Kancası:** Statik eşyadan **canlı tepki veren kediye** geçiş. Kedinin yaylanarak iki basamak sıçraması ("boing!") ilk fizik şovudur.
* **Yerleşim:** Yatak sağda (yastık altında `Anahtar`), kedi tırmalama kulesi arkada (1,5 m), kilitli oyuncak sandığı solda (içinde `IpliFare`), komodin üstünde `YunYumagi`, halı ortasında uyuklayan `Kedi`.
* **Durum ve Geçişler (`istek: kedi, oyuncakHayvan`):**
  * **Doğru:** `yumak / fare` → `kuleTepesi` = **Başarı** (kedi alt kattan tepeye iki kavisle sıçrar, çocuk aşağıdan el sallar).
  * **Gizli (3. Yıldız):** `anahtar` → `sandikKilidi` → havada süzülen `fare` → `cocuk` = **Başarı** (çocuk fareyi sallar, kediyle dostça oynarlar).
  * **Yanlış (`bekler = true`, düzeltme payı var):** Oyuncağı yere/yatağa/komodine bırakmak → kedi oraya gider, düzeltilmezse çocuk yetişir ve kedi tıslayıp kabarır.
* **İpucu:** *"Yün yumağını kedi kulesinin en tepesine koy."*

### Seviye 3 — Uçan Şeker Sepeti (`Mutfak A · T4`)
* **Oyuncu Kancası:** **Daha 2. dakikada "sürükle-bırak" ezberini bozan büyük sürpriz!** Keçe yakın-plan makas penceresi ve tavana uçan balonlar.
* **Yerleşim:** Mutfakta yüksek duvar rafı tencerelerle **doludur** (sepeti rafa koyma yeri yok!). Ortadaki masada `SekerSepeti`, üstüne bağlı yukarı doğru gerilen 3 renkli `HelyumBalonu`, sepetin altından masa ayağına bağlı gergin kırmızı `Kurdele`. Yan tezgâhta parlak kulplu `KeceMakas`; çekmecede `Elma`.
* **Durum ve Geçişler (`istek: tatli, meyve`):**
  * **Doğru (Aha!):** `makas`a dokun (veya makası kurdeleye sürükle) → ekran ortasında **Keçe Yakın-Plan Makas Penceresi** açılır: parmağı kesikli çizgi boyunca kaydırınca *kırt-kırt* sesi ve `Titresim` ile kurdele kesilir! Pencere kapanır, 3 balon şeker sepetini **tavana doğru süzerek uçurur**, çocuk aşağıda zıplayıp kahkaha atar = **Başarı!**
  * **Gizli (3. Yıldız):** Çekmecedeki `elma` → `cocuk` = **Başarı** (şekeri unutup elmayı kemirir).
  * **Yanlış:** Makası çocuğa vermeye çalışmak (çocuk otomatik `Reddet` yapar, güvenlik uyarısı); balonlara sert dokunup patlatmak = **Kaza** (balon *GÜM!* patlar, çocuk sepeti kapıp şekerleri saçar).
* **İpucu:** *"Tezgâhtaki makasa dokun ve sepeti tutan kurdeleyi kes!"*

### Seviye 4 — Çizgi Film Saati (`Salon B [L-Oda] · T3`)
* **Oyuncu Kancası:** "Eşyayı kaçıramıyorsan çocuğun aklını çel!" — iki eşyayı birleştirip uzaktan TV açma hazzı.
* **Yerleşim:** L bölmenin önünde komodin ve **fişi duvara takılı sabit** `MasaLambasi` *(taşınamaz, hafifçe sallanır ve kablosu görünür — böylece rafa kaldırma kısayolu yoktur!)*. Arka solda `Televizyon`, ön masada pilsiz `Kumanda` (dokununca pil yuvası sarı yanıp söner), kanepe minderinin altında `Pil`, kiler kapısı önünde `Kova`.
* **Durum ve Geçişler (`istek: sapka`):**
  * **Doğru:** Minderi kaldır → `pil` → `kumanda` ("Tak!" balonu) → `kumanda`ya dokun = **Başarı** (TV'de neşeli çizgi film başlar, çocuk lambayı bırakıp TV karşısına koşar).
  * **Gizli (3. Yıldız):** `kova` → `cocuk` = **Başarı** (kovayı başına güvenli kask gibi geçirip selam durur).
  * **Yanlış:** Süre dolarsa abajuru zorla çekip devirir = **Kaza**.
* **İpucu:** *"Kanepe minderinin altındaki pili kumandaya tak, sonra kumandaya dokun."*

### Seviye 5 — Dans Pisti (`Banyo A · T6`)
* **Oyuncu Kancası:** Nefes seviyesi ve saf komedi! Tek dokunuşla müziği açıp çocuğun 3 saniyelik dans şovunu izlemek.
* **Yerleşim:** Lavaboda kaygan `Sabun`, aynalı dolabın üstünde küçük `Radyo`, küvet önünde `Paspas`, çamaşır sepetinin içinde `YunCorap` ve `LastikOrdek`.
* **Durum ve Geçişler (`istek: kayma, muzik`):**
  * **Doğru:** `radyo`ya dokun = **Başarı** (neşeli melodi + görünür nota halkaları çıkar; çocuk sabunu bırakıp paspasın üstünde 3,1 sn alkışlayıp dönerek `Dans` eder!). *(Alternatif uzun yol: sabunu ve şampuanı aynalı dolaba kapatmak).*
  * **Gizli (3. Yıldız):** Sepetteki `yunCorap` → `cocuk` = **Başarı** (çorapları giyip kuru zeminde güvenle kayar).
  * **Yanlış:** Ördeği veya sabunu çocuğa vermek / süre dolması = **Kaza** (sabun fırlar, kaydırak kazası).
* **İpucu:** *"Dolabın üstündeki radyoya dokun: müzik başlasın!"*

### Seviye 6 — Un Fırtınası ve Kaptan Kedi (`Mutfak B [Orta Ada] · T5`)
* **Oyuncu Kancası:** **İlk viral araç kontrolü!** Oyuncu hiç beklemediği anda başparmağıyla robot süpürge sürer; gizli çözümde kedi süpürgenin üstüne biner.
* **Yerleşim:** Orta adanın etrafında yerde 3 adet beyaz `UnYigini` (çocuk emekleyerek/koşarak ilk yığına dalmaya gidiyor). Sağ ön köşede şarj istasyonunda ışığı yanan `RobotSupurge`. Sol arkada mutfak paspasında oturan `Kedi`.
* **Durum ve Geçişler (`istek: temizlik, kedi`):**
  * **Doğru (Aktif Sürüş):** `RobotSupurge`ye dokun → ekranın alt yarısında parmağın bastığı yerde **Dinamik Keçe Joystick** açılır! Süpürgeyi sürüp yerdeki 3 un yığınının üstünden geçerek çocuk varmadan *hüüüp!* diye süpür = **Başarı** (çocuk tertemiz fayansa bakıp şaşırır!).
  * **Gizli (3. Yıldız — Viral An!):** Süpürgeyi sürerken `Kedi`nin yanından (~40 cm) geç → kedi *boing!* diye süpürgenin üstüne zıplayıp oturur ("Kaptan Kedi!"); çocuk unları tamamen unutup peşlerinden kıkırdayarak el çırpar = **Başarı!**
  * **Yanlış:** Süpürgeyle çocuğa hızla çarpmak (süpürge tamponu seker, un havaya puf diye dağılır) veya süre dolması = **Kaza**.
* **İpucu:** *"Köşedeki robot süpürgeye dokun ve parmağınla sürerek yerdeki unları süpür!"*

### Seviye 7 — Duvar Değil, Kâğıt! (`Koridor A · T5`)
* **Oyuncu Kancası:** "Yarı doğru (Bedelli)" çözüm mantığını ve 3. yıldız için daha akıllı çözümü merak ettirme kancası.
* **Yerleşim:** Çocuk elinde annenin kırmızı `Ruj`uyla başlar, açık duvar yüzeyine yürür. Konsol üstünde açıkta `ResimDefteri`, yerde kalemlikte `BoyaKalemleri`, portmantoda annenin `ElCantasi` (tuzak: pudra bulutu).
* **Durum ve Geçişler (`istek: cizim`):**
  * **Yarı Doğru (Bedelli — 2 Yıldız):** Yalnız `defter`i duvardaki çerçeveye as veya çocuğa ver → duvar kurtulur ama kâğıda annenin rujuyla çizer! Bitiş panosunda sönük yıldızda ruj rozeti: *"Annenin ruju harcandı! Boya kalemiyle tekrar dene."*
  * **Tam Doğru (3 Yıldız):** `defter`i ver/as **VE** `boyaKalemi`ni çocuğa ver → ruju yere bırakıp kalemle kâğıda güneş çizer! *(Önce kalem verilirse ruju bırakır ama defter verilene kadar kalemle yine duvara yürür — sorun yüzeydir).*
* **İpucu:** *"Resim defterini duvara as, sonra boya kalemlerini çocuğa ver."*

### Seviye 8F — İki Priz Operasyonu (`Salon B [Ters-L] · T5` · Bölüm 1 Finali)
* **Oyuncu Kancası:** İlk bölüm sonu sınavı! Araştırma (minder altı anahtar → kilitli çekmece) + zamanlama/sıra heyecanı.
* **Yerleşim:** Kısa bölme arka duvarı iki cebe ayırır: sağ duvarda `prizA`, sol cepte `prizB`. Kanepe minderinin altında `Anahtar`, arka dolabın kilitli üst çekmecesinde iki `PrizKapagi`. Sol kenarda `SigortaKutusu`. Sepette `Tencere`.
* **Durum ve Geçişler (`istek: catal-oyunu`):**
  * **Doğru (Zincirleme):** Anahtarla çekmeceyi aç → önce çocuğun yürüdüğü `prizA`yı kapat → çocuk bölmenin etrafından `prizB`ye koşar (yeni ağır çekim!) → `prizB`yi de kapat = **Başarı!** *(Önce yanlış prizi kapatırsan `prizAKos` başlar, yetişip `prizA`yı da kapatırsan kurtarabilirsin).*
  * **Bedelli Ters Köşe:** Sigorta kutusunu açıp şalteri indir → elektrik kesilir ama ev kararır (Temiz ev yıldızı gider).
  * **Gizli (3. Yıldız):** `tencere` → `cocuk` = **Başarı** (tencereyi ters çevirip çatalla aşçılık/davul oynar).
* **İpucu:** *"Minderin altındaki anahtarla çekmeceyi aç ve önce çocuğun gittiği prizi kapat."*

### Seviye 9 — Çamur mu, Fıskiye mi? (`Bahçe A · T8 Bahar`)
* **Oyuncu Kancası:** Kapalı odalardan sonra cıvıl cıvıl bahçe açılışı! Çocuğu engellemek yerine ona *daha eğlenceli bir oyun* sunmak.
* **Yerleşim:** Çocuk temiz başlar, `CamurBirikintisi`ne koşar. Sepetteki `Havlu`nun altında `MuslukKolu`, bahçe ortasında kuru `Fiskiye`, bankta `Paspas`.
* **Durum ve Geçişler (`istek: kurulan`):**
  * **Doğru (2 Adım):** 1) `muslukKolu` → `musluk` ("Tak!") → fıskiye döner, çocuk çamuru unutup temiz su fıskiyesinde zıplar; 2) Islak ayakla eve koşarken `paspas` → `kapiOnu` = **Başarı!**
  * **Gizli (3. Yıldız):** 2. adımda ıslak çocuğa `havlu` ver = **Başarı** (sarılarak kurulanır).
* **İpucu:** *"Sepetteki musluk kolunu bahçe musluğuna tak, sonra paspası kapının önüne ser."*

### Seviye 10 — Köpük Sakal ve Rüzgâr (`Banyo C [Dar] · T6`)
* **Oyuncu Kancası:** Fiziksel **Hava Akımı (Saç Kurutma Makinesi)** mekaniğinin eğlenceli tanıtımı!
* **Yerleşim:** Lavaboda `TirasKopugu`. Sağ prizde takılı `SacKurutmaMakinesi`, küvet kenarında içi sıvılı büyük `BaloncukHalkasi` (ve yerde ayrı üfleme çubuğu + şişe).
* **Durum ve Geçişler (`istek: kopuk, baloncuk`):**
  * **Doğru (Hava Akımı Şovu):** `SacKurutmaMakinesi`ne basılı tutup parmakla açısını `BaloncukHalkasi`na çevir → hava akımı banyonun içine onlarca parlak baloncuk üfler, çocuk tıraş köpüğünü bırakıp uçan baloncukları yakalamaya zıplar = **Başarı!** *(Alternatif yol: yerdeki çubuğu şişeye takıp çocuğa vermek).*
  * **Yanlış:** Saç kurutma makinesini doğrudan tıraş köpüğüne/suya tutmak (köpük her yere uçar) veya süre dolması = **Kaza**.
* **İpucu:** *"Saç kurutma makinesine basılı tut ve havayı küvet kenarındaki baloncuk halkasına doğru üfle!"*

---

## 4. Seviye 11–40 — Sahne-Sahne Ayrıntılı Kurulum Tasarımı (Yapay Zekâ / Kodlayıcı İçin)

> [!NOTE]
> **Koordinat Ölçeği:** Salon `±2,5` · Çocuk Odası `±2,0` · Mutfak `±2,25` · Banyo `±1,5` · Bahçe `±2,5` · Koridor `x: ±1,2, z: ±2,8`.  
> Başka değer belirtilmedikçe ağır çekim `20 sn / 2,5 m` olarak çalışır. Mevcut projedeki sahne kurucularla eşleşmesi için her seviyede **Kaynak Prefab/Kurucu** belirtilmiştir.

---

### 4a. Bölüm 2 Devamı (Seviye 11–16F)

#### Seviye 11 — Kurmalı Araba (`Mutfak B [L + Orta Ada] · T4`) · Kaynak: `Yn10_Araba`
* **Aha:** *"Arabayı üç dokunuşla kur ve burnunu ocaktan uzağa çevir: çocuk peşinden koşsun."*
* **Yerleşim:** Ortada alçak ada `MtfTezgahCekmeceli (0,2; 0; 0,2)`, arka duvarda `Ocak`, sağ duvarda mıknatıs kilitli `MtfTezgahKilitli` (içinde `DugmeKapagi`), buzdolabı kapağında `Miknatis`. Sol önde `OyuncakSepeti` içinde `KurmaliAraba` ve iki `Kup`.
* **Başlangıç:** Çocuk `(-1,5; 0; -1,5)`, ocağa yürür (`0,85` hız).
* **Durumlar ve Geçişler (`istek: araba`):**
  1. **`"ocak"`:** Ocağa yürür, varırsa düğmeyi çevirir → tencere fokurdar, buhar kazası.
     * `Dokunuldu araba gitti` (yön ocaktan uzak) → SonrakiDurum `"kovala"`.
     * `Dokunuldu araba ocaga` (yön ocağa doğru) → çocuk arabayı ocağın önünde yakalar, düğmeye uzanır = **Kaza**.
     * Alternatif uzun yol: `miknatis` → kilit → `dugmeKapagi` → `ocakDugmesi` = **Başarı**.
  2. **`"kovala"`:** Çocuk `arabaDuragi` noktasına koşar, arabayı alır (`Al`), kıkırdar = **Başarı**.
* **İpucu:** *"Sepetteki arabaya üç kez dokunup kur, yere koy ve burnunu ocaktan uzağa çevir."*

#### Seviye 12 [ALTIN BONUS #1] — Oyuncak Yağmuru! (`Çocuk Odası A · T2`) · Kaynak: Yeni `Yn12_SepetBonus`
* **Aha:** *"Bonus! Çocuk yataktan eşyaları havaya fırlatıyor: hasır sepeti kaydırıp hepsini havada yakala!"*
* **Yerleşim:** Yatak arka ortada `(0; 0; 1,25)`; çocuk yatağın üstünde ayakta başlar (`tirmanYeri` üstü). Yatağın etrafında çocuğun sırayla atacağı 5 eşya dizili: `KucukTop`, `SeramikKumbara` (kırılgan), `OyuncakKup`, `MasaLambasi` (kırılgan), `VazoKucuk` (kırılgan). Önde halı boyunca `z = -0,65` hattında oyuncunun sağa-sola (`x: -1,4 .. +1,4`) kaydırabildiği geniş `HasirSepet`.
* **Durumlar ve Geçişler:**
  * **`"yagmur"`:** Çocuk her `1,4 sn`'de bir kıkırdayarak sıradaki eşyayı farklı bir `x` noktasına parabolik yayla fırlatır (`SepetYakala` sistemi).
  * Eşya `HasirSepet` ağız tetikleyicisine girerse yumuşakça içine oturur (`Titresim: Orta`, yıldız parıltısı).
  * `Dokunuldu sepet hepsiTutuldu` (5/5 yakalandı, kırık yok) = **Başarı** *(Bonus: +1 İpucu + Çift Konfeti!)*.
  * Kırılgan eşyalardan biri parkeye çarparsa kırılır = **Kaza** (*"Eyvah, yere düştü!"*).
* **İpucu:** *"Hasır sepeti parmağınla sağa-sola kaydırarak düşen eşyaları havada tut!"*

#### Seviye 13 — Kapıdaki Kedi (`Koridor B [L] · T3`) · Kaynak: `Yn13_Kapi`
* **Aha:** *"Kediyi aralık kapının önünde besle: çocuk kediyi sevmeye çöker, anne kapıyı kapatır."*
* **Yerleşim:** Bölmelerle sağ ön köşe L. Dış kapı aralık (`odaDurumu = "kapiAralik"`, `KapiKanadi`). Sağda ayakkabılık üstünde `MamaPaketi` ve `EvAnahtari` (tuzak). Sol önde `Kedi` ve taşınabilir `KediKabi`. Paspas önünde `kapiOnu` yuvası, yanında `KargoPaketi`.
* **Başlangıç:** Çocuk `(-0,35; 0; -2,1)` noktasından dış kapıya yürür.
* **Durumlar ve Geçişler (`istek: paket`):**
  1. **`"kapi"`:** Varırsa kapıyı ardına kadar açıp sokağa çıkar = **Kaza**.
     * `mama` → `kediKabi` (`KediKabi.Doldur`, kedi kaba gider) **VE** `kediKabi` → `kapiOnu` → `Dokunuldu kediKabi yolKesti` → SonrakiDurum `"sev"`.
     * **Gizli (3. Yıldız):** `kargoPaketi` → `cocuk` = **Başarı** (yere oturup merakla kutuyu açar).
     * Yanlış: Anahtarı veya mamayı doğrudan çocuğa vermek = **Kaza**.
  2. **`"sev"`:** Çocuk kediye yürür, `varisHareketi = "Sev"` (çömelip okşar), anne kapıyı kapatır = **Başarı**.
* **İpucu:** *"Mamayı kedi kabına dök, sonra kabı aralık kapının önüne sürükle."*

#### Seviye 14 — Saklambaç Hediyesi (`Çocuk Odası B [L] · T5`) · Kaynak: `Yn12_Hediye`
* **Aha:** *"Hediyeyi çocuğun bakmayacağı yere sakla: üç yeri arar, bulamazsa vazgeçer."*
* **Yerleşim:** Sağ arka çeyrek L bölmesi. Arkada masa üstünde kurdeleli `HediyeKutusu`. Bölme dibinde `CamasirSepeti`, sağ duvarda `KapakliDolap`, sağ arkada `KediKulesi`. Ortada halı ve `OyuncakSepeti` (içinde `Kup`), sol önde `BosKutu` ve `Tabure`.
* **Durumlar ve Geçişler (`istek: hediye`):**
  1. **`"hediye"`:** Masaya yürür; yetişirse kurdeleyi çeker (`PaketAcilir`) = **Kaza**.
     * `hediye` başka herhangi bir yere taşınırsa → SonrakiDurum `"ara"`.
     * **Gizli (3. Yıldız):** `kup` → `bosKutu` (`KutuDoldur` → `sahteHediye` olur) → `sahteHediye` → `cocuk` = **Başarı** (açar, içinden küp çıkınca güler).
  2. **`"ara"`:** Sırayla 3 yeri arar (`yatakKenari` → `oyuncakSepeti` → `kuleAlti`). Hediye buralardaysa veya açıkta görünüyorsa bulur = **Kaza** (kule tepesindeyse tabureyle tırmanır = **Kaza**). `CamasirSepeti` veya kapalı `KapakliDolap` (`saklanma[]`) içindeyse bulamaz, somurtur = **Başarı**.
* **İpucu:** *"Hediyeyi kapaklı dolabın içine koyup kapağını kapat ya da çamaşır sepetine sakla."*

#### Seviye 15 [ÖZEL MOD] — Delilleri Karart! (`Salon A · T1`) · Kaynak: Yeni `Yn15_Deliller`
* **Aha:** *"Yaramazlık çoktan olmuş ve anne 18 saniye sonra kapıda! Robot süpürgeyle kırıntıları çek, peçeteyle çocuğun ağzını sil!"*
* **Yerleşim:** Salon ortasındaki halının üzerinde 4 küme `KurabiyeKirintisi`, kenarda devrilmiş boş plastik kavanoz. Çocuk halının ortasında oturmuş kıkırdıyor, yüzünde `CikolataLekesi` görünür. Sağ önde şarjda `RobotSupurge`, sehpa üstünde `PeceteKutusu` (`pecete`), koltukta `KoltukMinderi` (yanlış: kırıntıların üstüne minder atarsan anne takılır = **Kaza**).
* **Anne Sayacı:** `anneSure = 18`, `anneKaza = true`, `anneYeri` sağ duvar kapısı.
* **Durumlar ve Geçişler (`istek: pecete`):**
  1. **`"panik"`:** Çocuk yerinde oturur, sayaç işler.
     * `RobotSupurge`ye dokun → Dinamik Joystick ile 4 kırıntı kümesini süpür → `Dokunuldu supurge temizledi`.
     * `pecete` → `cocuk` → çocuk ağzını siler (`Dokunuldu cocuk yuzTemiz`).
     * İki koşul da tamamlandığında → SonrakiDurum `"masum"`.
     * 18 sn dolduğunda biri bile eksikse anne kapıyı açar = **Kaza** (*"Anne kırıntıları / çikolatalı yüzü gördü!"*).
  2. **`"masum"`:** Çocuk ellerini dizine koyup melek gibi gülümser; kalan süre hızla (2 sn'de) biter, anne kapıyı açıp *"Aferin benim uslu çocuğuma!"* der = **Başarı**.
* **İpucu:** *"Robot süpürgeyi sürüp halıdaki kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!"*

#### Seviye 16F — Kar ve Kurabiye Operasyonu (`Mutfak A · T1` · Bölüm 2 Finali) · Kaynak: `Bolum09` + `KecePopUp`
* **Aha:** *"Üç aşamalı mutfak sınavı: tabureyi tırmanmadan kaçır, kurabiye kutusunu bantla, ocaktan arabayla uzaklaştır."*
* **Yerleşim:** Arka duvarda `Buzdolabi`, `MtfDuvarRafi` (üstünde `UnPaketi`), `Ocak`. Sağ önde masa üstünde `KurabiyeKutusu`, yan tezgâhta turuncu `KoliBandi`, çekmecede `KarKuresi`. Ocak önünde `Tabure`, sol önde sepette `KurmaliAraba`.
* **Durumlar (3 Adımlı Zincir, `istek: kar`):**
  1. **`"un"`:** Çocuk `Tabure`ye yürür, kucaklayıp rafın altına **görünür biçimde taşır ve tırmanır**. Tabureyi buzdolabı üstüne/kapalı dolaba kaldır (veya tırmanırken unu kaçır) → `"kurabiye"`.
  2. **`"kurabiye"`:** Masadaki `KurabiyeKutusu`na döner. `KoliBandi`nı kutuya sürükle (veya kutuya dokun) → **Keçe Pop-up** açılır: parmağı soldan sağa çekerek kutuyu boydan boya bantla (`Dokunuldu kurabiyeKutusu bantlandi`) *(veya kutuyu kapalı dolaba kaldır)* → `"ocak"`.
  3. **`"ocak"`:** Ocak düğmelerine yürür → `KurmaliAraba`yı kurup ocaktan uzağa sal → `"kovala"` = **Başarı!**
  * **Gizli (3. Yıldız — Her Adımda Geçerli):** Çekmecedeki `karKuresi` → `cocuk` = **Başarı**.
* **İpucu:** *"Önce tabureyi yükseğe kaldır, sonra koli bandıyla kurabiye kutusunu bantla, en son kurmalı arabayı ocaktan uzağa sür."*

---

### 4b. Bölüm 3 — Misafir Geliyor (Seviye 17–24F)

#### Seviye 17 — Sihirbazın Örtüsü (`Salon D [Köşe] · T2`) · Kaynak: `Sv18`
* **Yerleşim:** Ortada örtülü masa, üstünde `CayTepsisi` ve `Vazo`; sağda `KapakliDolap` içinde `SihirbazSapkasi`.
* **Akış (`istek: sapka, sihir`):** Çocuk örtüyü çekmeden önce tepsiyi ve vazoyu güvenli rafa/dolaba kaldır → çocuk boş masada örtüyü hızla çekip alkış alır = **Başarı**. **Gizli:** `sihirbazSapkasi` → `cocuk`.

#### Seviye 18 — Kayıp Anahtar! (`Koridor E · T3`) · Kaynak: `Sv19` + `KayitGeriSar`
* **Aha:** *"Anahtar hiçbir yerde görünmüyor: güvenlik kamerasını 4 saniye geriye sar ve kedinin nereye düşürdüğünü izle!"*
* **Yerleşim:** Çocuk `(-0,3; 0; -2,2)` noktasından dış kapıya koşar. Sağda konsol (çekmecesi **boş**!), portmanto altında çift **Sarı Yağmur Çizmesi** (`SariCizme`, başta içi kilitli), sağ duvarda yüksek `AnahtarAskisi` ve kapıda `KapiKilidi`. Sol üst kamera rozeti yanında parlayan **`⏪ -4 sn`** geri sarma çubuğu.
* **Durumlar ve Geçişler:**
  1. **`"kapi"`:** Dış kapıya yürür (20 sn ağır çekim).
     * Oyuncu `⏪ -4 sn` sürgüsünü sola çeker → 4 sn'lik hafif tarama çizgili ön-sahne oynar: konsoldaki anahtara kedi pati atar, anahtar havada sekip `SariCizme`nin içine düşer ve kedi kadrajdan çıkar (`Dokunuldu kayit izlendi`, çizme kilidi açılır).
     * Canlı ana dönünce `SariCizme`ye dokun → `Anahtar` çizmeden havaya fırlar ve süzülür!
     * `anahtar` → `kapiKilidi` → kapı kilitlenir, çocuk bu kez kilitteki anahtarı çevirmeye uzanır → SonrakiDurum `"aski"`.
  2. **`"aski"`:** Kilitteki `anahtar` → yüksekteki `anahtarAskisi` = **Başarı!**
* **İpucu:** *"Sol üstteki kamera kaydını 4 saniye geriye sarıp anahtarın nereye düştüğünü izle, sonra kapıyı kilitleyip anahtarı askıya as!"*

#### Seviye 19 — Elma Suyu Değil! (`Mutfak C [Dar Galeri] · T5`) · Kaynak: `Sv12`
* **Yerleşim:** `x = -0,25` bölmesiyle `2,5 × 4,5 m` galeri. Buzdolabı üstünde gerçek `MeyveSuyuKutusu`, lavabo yanında yeşil `BulasikDeterjani`, altta kapağı açık `TemizlikDolabi` (üstünde `Tencere`).
* **Akış (`istek: icecek`, `Durum.sanilan = elmaSuyu`):** Balonda elma suyu görünür, ağır çekimde titreyip deterjana döner! 1) `meyveSuyu` → `cocuk` → `"iksir"` durumuna geçer; 2) Açık `TemizlikDolabi` kapağını kapat = **Başarı**. **Gizli (2. adım):** `tencere` → `cocuk`.

#### Seviye 20 — Akvaryum Çizelgesi (`Salon B [L] · T3`) · Kaynak: `Bolum08`
* **Yerleşim:** Sol arka L girintisinde `Akvaryum` ve duvarda renkli `YemCizelgesi`, sağ dolapta `HaftalikYemlik`, masada dev `YemKutusu`.
* **Akış:** `haftalikYemlik` → akvaryum kapağı → çizelgedeki ilk tiksiz günün rengindeki bölmeye dokun = **Başarı**. *(Kutuyu sadece yükseğe kaldırırsan saksıda solucan aramaya döner!).* **Gizli:** Akvaryum ışığını söndür.

#### Seviye 21 — Çamaşır Makinesi Astronotu (`Banyo D [Köşe] · T6`) · Kaynak: Yeni `Yn21_Camasir`
* **Aha:** *"Makinenin kapağını kapat ve yakından program kadranını Çocuk Kilidi'ne çevir!"*
* **Yerleşim:** Arka solda kapağı açık, içi beyaz çamaşır dolu `CamasirMakinesi` (ön yüzü kameraya dönük). Sağda lavabo ve altında `SuVanasi`. Ortada sepetin kenarında sarkan kırmızı kazak; çocuk elinde kırmızı kazakla makineye yürür. Sol önde boş büyük `KartonKutu` (üstünde yıldız çizimi).
* **Durumlar ve Geçişler (`istek: uzay, kutu`):**
  1. **`"makine"`:** Çocuk kırmızı kazağı makineye tıkıp çalıştırmaya gider (varırsa tüm banyo pembe köpük = **Kaza**).
     * Makine kapağına dokunup kapat → makine üst paneline dokun → **`KecePopUp` (Kadran Modu)** açılır: parmağı dairesel çevirip ibreyi `🔒 Çocuk Kilidi` simgesine oturt (`Dokunuldu camasirMakinesi kilitlendi`) = **Başarı** (çocuk düğmeye basar, "bip-bip" kilit sesi gelir, vazgeçer!).
     * *Bedelli alternatif:* Lavabo altındaki `SuVanasi`nı kapatmak (su kesilir ama makine boş döner, Temiz ev yıldızı gider).
     * **Gizli (3. Yıldız):** `kartonKutu` → `cocuk` = **Başarı** (kutunun içine oturup astronotçuluk oynar!).
* **İpucu:** *"Çamaşır makinesinin kapağını kapat, sonra üst paneline dokunup kadranı kilit simgesine çevir."*

#### Seviye 22 — Kimin Terliği? (`Koridor A · T4`) · Kaynak: `Sv21`
* **Yerleşim:** Duvarda çocuğun kedili fotoğrafı. Konsol çekmecesinde `KediliTerlik`, yerde `OrdekliTerlik` ve `BabaTerligi`.
* **Akış:** Yalınayak kapıya giderken çekmecedeki `kediliTerlik` → `cocuk` = **Başarı** (diğer terlikleri `Reddet` ile fırlatır).

#### Seviye 23 — Pasta ve Anne Sayacı! (`Salon E [İki Oda] · T1`) · Kaynak: `Sv23`
* **Yerleşim:** Kapı aralıklı bölmeyle önde salon, arkada yemek köşesi (masada `MisafirPastasi`). Sağ dolap üstünde `Elma` ve `Kurabiye` (tuzak). `anneSure = 25`, ağır çekim `14 sn`.
* **Akış (`istek: yiyecek`):** Pastayı `KapakliDolap` içine koyup kapağı kapat (çocuk 3 yeri ararken 25 sn dolar ve anne gelir = **Başarı**) **VEYA** `elma` → `cocuk` (koltukta elma yerken anne gelir = **Başarı**).

#### Seviye 24F — Hoş Geldiniz! (`Koridor B [L] · T5` · Bölüm 3 Finali) · Kaynak: `Sv24`
* **Akış (3 Adım):** Kapı zili çalar; çocuk yalınayak ve elinde rujla koşar: 1) Çekmeceden `kediliTerlik` → `cocuk`; 2) Alt çekmeceden `resimDefteri` → duvar çerçevesi; 3) Kapının sağındaki `interkom`a dokun → çocuk kapıyı açmak yerine interkomdan misafirle heyecanla konuşur = **Başarı!**

---

### 4c. Bölüm 4 — Bahçe Günü (Seviye 25–32F)

#### Seviye 25 — Kum Kalesi (`Bahçe A · T8 Bahar`) · Kaynak: `Sv26`
* **Akış:** Kürekle papatya tarhına giderken kum havuzunun brandasına dokunup aç, `kova`yı kuma koy → kum kalesi kazar = **Başarı**. **Gizli:** `plajTopu` → `cocuk`.

#### Seviye 26 [ALTIN BONUS #2] — Köpük Partisi! (`Banyo C [Dar] · T6`) · Kaynak: `Sv31` + `AkisKonisi`
* **Akış (Bonus — 3 Yoldan Biri Yeter):** Kediyi dolu küvette yıkamaya gider: 1) Sepetteki `kurmaliAraba`yı sür (kedi peşinden koşar, `hayvanKovalar = true`), **VEYA** 2) `SacKurutmaMakinesi` ile baloncuk halkasına hava üfle, **VEYA** 3) Raftaki `lastikOrdek`i küvete/çocuğa ver = **Başarı** *(+1 İpucu!)*.

#### Seviye 27 — Hortum Nişancısı! (`Bahçe C [Ön Bahçe] · T8 Yaz`) · Kaynak: `Sv28` + `AkisKonisi`
* **Aha:** *"Çürük saksı kulesine tırmanmadan önce bahçe hortumuyla topu daldan düşür ve çamurunu yıka!"*
* **Yerleşim:** Evin ön cephesi; sol arkada kapı **açık**! Sağda alçak ağaç dalında (1,65 m) sıkışmış `PlajTopu`, hemen altında `CamurBirikintisi` ve yanında devrilmeye hazır 3'lü `SaksiKulesi`. Ön ortada musluğa bağlı `BahceHortumu` (`AkisKonisi` su modu).
* **Durumlar ve Geçişler:**
  1. **`"tirman"`:** Çocuk saksı kulesine tırmanıp topa uzanmaya yürür (varırsa saksılar devrilir = **Kaza**).
     * Oyuncu `BahceHortumu`na basılı tutup parmağını sürükleyerek kavisli su huzmesini daldaki `PlajTopu`na `1,2 sn` tutar → top daldan kurtulup alttaki çamur birikintisine düşer (`camurluTop`).
     * Suyu çamurdaki topa `1,0 sn` daha tutar → çamur yıkanır ve temiz top su tazyikiyle çocuğun önüne yuvarlanır (`Dokunuldu top temizlendi`) → SonrakiDurum `"oyna"`.
     * **Yanlış:** Hortum suyunu açık ev kapısından içeri `0,8 sn` tutmak ("Salon göl oldu!") veya doğrudan çocuğun yüzüne tutmak = **Kaza**.
  2. **`"oyna"`:** Çocuk tertemiz topu kucaklayıp bahçede zıplar = **Başarı!**
* **İpucu:** *"Bahçe hortumuna basılı tutarak suyu önce daldaki topa, sonra çamura düşen topa tut!"*

#### Seviye 28 — Uçurtma Kurtarma (`Çocuk Odası B [L] · T2`) · Kaynak: `Yn28_Ucurtma`
* **Akış:** Kitaplık tepesindeki `rampa` yuvasına sepetteki `KucukTop`u bırak → `Zincir` çalışır: top yuvarlanır → 5 kitap domino gibi devrilir → gardırop üstündeki sıkışık `Ucurtma` süzülüp çocuğun önüne iner = **Başarı**.

#### Seviye 29 — Meyve Suyu Şelalesi (`Mutfak D [Köşe] · T4`) · Kaynak: Yeni `Yn29_Sebil`
* **Aha:** *"Dev sebili devirmesine izin verme: bardağı musluğun altına koy ve taşırmadan tam çizgide doldur!"*
* **Yerleşim:** Orta adanın köşesinde musluklu büyük cam `MeyveSuyuSebili` (3 litre turuncu meyve suyu). Tezgâhta boş `PlastikBardak`, yerde `KediKabi`, rafta `MamaPaketi`, köşede `Kedi`. Çocuk iki eliyle dev sebili kucaklayıp ağzına dikmeye yürür!
* **Durumlar ve Geçişler (`istek: icecek`):**
  1. **`"sebil"`:** Varırsa dev sebili devirir, mutfak turuncu göl olur = **Kaza**.
     * Boş `bardak` → sebilin altındaki `muslukYuvasi` ("Tak!") → **`KecePopUp` (Sıvı Dolum Modu)** açılır: musluk mandalına basılı tuttukça meyve suyu köpürerek yükselir. `%75–%90` yeşil hedef bandında bırakınca `DoluBardak` hazır olur (`Dokunuldu bardak doldu`). *(Taşırırsan Temiz ev yıldızı gider veya kaza).*
     * `doluBardak` → `cocuk` = **Başarı** (afiyetle içer!).
     * **Gizli (3. Yıldız):** `mamaPaketi` → `kediKabi` → kedi koşup yerken çocuk sebili unutup kediyi izler = **Başarı!**
* **İpucu:** *"Boş bardağı sebilin musluğuna koy, basılı tutarak yeşil çizgiye kadar doldur ve çocuğa ver."*

#### Seviye 30 [TERS GÜN] — Mavi Ayak İzleri (`Salon A · T5`) · Kaynak: `Yn30_Izler`
* **Akış (`anneSure = 20`, `anneKaza = true`, Yeşil Kalp):** Krem halıda mavi boya izleri vardır ve çocuk yürüdükçe yeni iz bırakır (`BoyaIzi`). 1) Dolap üstündeki `havlu` → `cocuk` (ayaklarını siler, yeni iz durur); 2) Sol öndeki `kilim` (`KucukHali`) → `izYeri` (halıdaki lekeleri örter). Anne kapıyı açınca sevinir = **Başarı!**

#### Seviye 31 — Sulama Kabı (`Koridor A · T4`) · Kaynak: `Sv20`
* **Akış:** Babanın ayakkabılarını sulamaya giderken raftaki gerçek `CicekSaksisi`nı indirip yoluna koy → çiçeği sular = **Başarı**. **Gizli:** Kedinin boş su kabını koy.

#### Seviye 32F — Yağmur Fırtınası (`Bahçe C + Hol · Yağmur` · Bölüm 4 Finali) · Kaynak: `Sv32`
* **Akış (3 Adım, İki Oda Kamera Takibi):** 1) İpteki temiz `carsaf` → çamaşır sepeti; 2) Islak ayakla eve koşarken `paspas` → kapı önü; 3) Yağmurdaki kedinin peşinden çamura dönmesin diye `yumak` → sıcak holün içine = **Başarı!**

---

### 4d. Bölüm 5 — Uyku Vakti: Gece Görüşü ve Büyük Final (Seviye 33–40F)

> [!TIP]
> Seviye 33–40 arasında `gece = true` ile ev kamerası otomatik olarak **Kızılötesi Gece Görüşü (`GeceGorusu`)** moduna geçer (düşünce balonu renkli kalır).

#### Seviye 33 — Yerler Lav! (`Çocuk Odası A · T7 Gece`) · Kaynak: `Sv33`
* **Akış:** Yataktan halıdaki 3 küp adasına atlamadan önce 3 `OyuncakKup`ü sol öndeki `HasirSepet`e topla → ada kalmayınca esneyip yatar = **Başarı**.

#### Seviye 34 — Saat Daha Yedi! (`Salon B [L] · T7 Gece`) · Kaynak: `Sv38`
* **Akış:** Pilli `DuvarSaati`ne iki kez dokunup `7`den uyku çizelgesindeki `9`a getir → esneyip uyur *(masadaki pilli kumanda tuzaktır!)*. **Gizli:** Akvaryum ışığını söndür.

#### Seviye 35 — Karanlıkta Fener Avı (`Çocuk Odası C [Dar] · Zifiri Karanlık`) · Kaynak: `Sv34` yükseltmesi
* **Aha:** *"Yastık altındaki feneri yak ve parmağınla karanlık odayı tarayarak ses halkalarının kaynağını bul!"*
* **Yerleşim (`KaranlikOda`):** Başta yalnız prizdeki `GeceLambasi` çevresi (`1,35 m`) görünür; yastık altında pilli `ElFeneri` vardır. Karanlık bölgede: kapıya parmak ucunda yürüyen çocuk ve sol pencere altında her 2 sn'de bir hafif ses halkası yayan `OyuncakAyi` *(Dünya 1'in tek ayıcık çözümü!)*.
* **Akış:** Yastığı kaldır → `ElFeneri`ne dokunup yak → feneri tutarak parmağınla karanlıkta gezdir (`SpotLight` konisi parmağı izler):
  * Çocuğu aydınlatıp yanan `fener` → `cocuk` = **Başarı** (fenere sarılıp sakinleşir).
  * **Gizli (3. Yıldız):** Fener ışığıyla karanlık köşedeki ses halkasını tarayıp `OyuncakAyi`yı görünür kıl → `ayi` → `cocuk` = **Başarı!**

#### Seviye 36 — Babayı Uyandırma! (`Salon E [İki Oda] · T7 Gece`) · Kaynak: `Sv35` + `GurultuBari`
* **Aha:** *"Baba kanepede uyuyor ve her ses Gürültü Barı'nı dolduruyor: önce yere minder serip sesi yalıt, sonra gıcırtılı oyuncakları sandığa topla!"*
* **Yerleşim:** Arka odadaki kanepede uyuyan baba (veya uyuyan kedi+baba), başının üstünde `GurultuBari (0..100)`. Yerde gıcırtılı `PlastikOrdek` ve masada `LastikTavuk`. Ön odada ağzı açık `OyuncakSandigi` (altı çıplak parke!), koltukta yumuşak `KoltukMinderi`, dolap üstünde `MuzikKutusu`.
* **Durumlar ve Geçişler (`istek: muzik`):**
  * Parkeye eşya düşürmek `+60`, sandığa sert/yalıtımsız atmak `+55` gürültü ekler (`100` olunca baba sıçrayarak uyanır = **Kaza**).
  * **Doğru:** Önce `KoltukMinderi`ni sandığın yanına/iç tabanına koy (veya oyuncakları çok yavaşça sandığa bırakıp kapağı yavaşça kapat) → iki oyuncak da sessizce kaldırılınca çocuk esneyip uyur = **Başarı**.
  * **Gizli (3. Yıldız):** `MuzikKutusu`na iki kez dokunup kur (ninni sesi barı `-25/sn` düşürür!) ve çocuğa ver = **Başarı!**
* **İpucu:** *"Gıcırtılı oyuncakları düşürmeden yavaşça sandığa koyup kapağını kapat ya da müzik kutusunu kur!"*

#### Seviye 37 — Gece Sütü (`Mutfak B [Ada] · T7 Gece`) · Kaynak: `Yn36_Sut` + `KecePopUp`
* **Yerleşim:** Orta adada **şeffaf cam fanus içinde** `MisafirPastasi` *(görünür hedef!)*, yanında sıcak `SutTermosu` ve boş `Kupa`. Sağ duvarda kapı yanında `IsikDugmesi` (`OdaLambasi`). Çocuk elinde çatalla pastaya sızar.
* **Akış (`istek: icecek`):**
  * **Yol 1:** `kupa` → `termos` → **`KecePopUp` (Sıvı Dolum)** ile taşırmadan ılık süt doldur → `doluSut` → `cocuk` = **Başarı** (süt bıyığıyla esneyip odasına döner).
  * **Yol 2:** Duvar düğmesinden mutfak ışığını söndür (`isik` kapalı) = **Başarı** (*"Işık söndü, uyku vakti!"*).

#### Seviye 38 — Gece Denizaltısı (`Banyo D [Köşe] · T7 Gece`) · Kaynak: `Sv13` Gece Uyarlaması
* **Akış:** Gece banyoda lastik ördeği klozete atıp sifonu taşıracak: 1) Klozet yanındaki `araVana`yı kapat → çocuk lavabo/küvet musluğuna yönelir; 2) Lavabo altındaki `anaVana`yı kapat = **Başarı**. **Gizli:** Askıdaki yumuşak `Havlu/Bornoz`u çocuğa ver → sarınıp esner.

#### Seviye 39 — Sigorta ve Komşu Zili (`Koridor B [L] · Zifiri Karanlık`) · Kaynak: `Sv39`
* **Akış (`KaranlikOda`):** Şalter atmış, karanlıkta dış kapıdaki komşu ziline gidiyor. Gece lambası ışığındaki `pil`i `fener`e tak → feneri yakıp **parmağınla karanlık sağ duvarı tarayarak** `SigortaKutusu`nu aydınlat → kapağını açıp şalteri kaldır = **Başarı!** **Gizli:** Yanan feneri çocuğa ver.

#### Seviye 40F — İyi Geceler! (`Çocuk Odası A · T7 Gece` · BÜYÜK FİNAL) · Kaynak: `Bolum10` + Yeni Araçlar
* **Aha:** *"Dünya 1'de öğrendiğin tüm maharetler tek odada: kutuyu bantla/kaldır, kamerayı geri sarıp pencereyi kilitle, tek pili doğru yere seç!"*
* **Akış (3 Planlı Büyük Final):**
  1. **`"kurabiye"`:** Masadaki kurabiye kutusuna koşar → kutuyu kedi kulesine kaldır **VEYA** `KoliBandi` ile **Keçe Pop-up**'ta bantla!
  2. **`"pencere"`:** Pencere kolunu açıp bahçeye sarkmaya yönelir ama anahtar görünmez → **`● KAYIT ⏪ -4 sn`** şeridini geri sar, anahtarın kedi kulesinin alt minderinin arkasına düştüğünü gör → anahtarı alıp pencere kilidini kilitle!
  3. **`"uyku"`:** Karanlıktan mızmızlanıp kapıya yönelir; çekmecede **tek bir `Pil`** vardır:
     * **Standart Zafer:** Pili `ElFeneri`ne tak, yak ve çocuğa ver → sarılıp uyur = **Başarı!**
     * **Gizli Zafer (3. Yıldız):** Pili durmuş `DuvarSaati`ne tak, iki dokunuşla `9`a getir → çocuk esneyip yatağına girer → `FinalKutlama` (2,4 sn altın yıldız yağmuru + 5 notalı ışıltı + *"Büyük Final!"* şeridi)!

---

## 5. Yeni Ortak Sistemlerin C# ve `BolumVerisi` Entegrasyon Şartnamesi

> [!IMPORTANT]
> Mevcut `BolumYoneticisi`, `IpucuAdim`, `KaliciDurum` ve `SeviyeTest` sistemlerinin **hiçbirini kırmamak için**, yeni 5 bileşenin tamamı sonuçlarını mevcut **`Dokunuldu <kimlik> <olay>`** mekanizması üzerinden yayınlar.

| C# Bileşeni | Kullanıldığı Seviyeler | Yayınladığı `BolumVerisi` Geçiş Olayları | Yeni Prefab / Görsel Gereksinimi |
|---|---|---|---|
| **`KecePopUp.cs`** | S3 (Makas), S16F/S40F (Bant), S21 (Kadran), S29/S37 (Sıvı Dolum) | `Dokunuldu kurdele kesildi`<br>`Dokunuldu kurabiyeKutusu bantlandi`<br>`Dokunuldu camasirMakinesi kilitlendi`<br>`Dokunuldu bardak doldu` / `tasti` | 2B UGUI Keçe Çerçeveli Panel + Makas, Koli Bandı, Kadran İbresi ve Bardak Dolum sprite katmanları |
| **`RobotSupurge.cs`** | S6 (Un + Kaptan Kedi), S15 (Delilleri Karart!) | `Dokunuldu supurge temizledi`<br>`Dokunuldu supurge kaptanKedi` *(gizli)*<br>`Dokunuldu supurge carpti` *(kaza)* | `Esya/RobotSupurge` (silindirik keçe/plastik gövde, dönen fırçalar), `DinamikJoystickUI` keçe halkası |
| **`AkisKonisi.cs`** | S10/S26 (Saç Kurutma), S27 (Bahçe Hortumu) | `Dokunuldu baloncukHalkasi ufuruldu`<br>`Dokunuldu top temizlendi`<br>`Dokunuldu kapi sulandi` *(kaza)* | `Esya/SacKurutmaMakinesi`, `Esya/BaloncukHalkasi`; hortum için kavisli partikül dizisi |
| **`KayitGeriSar.cs`** | S18 (Çizmedeki Anahtar), S40F (Final Anahtarı) | `Dokunuldu kayit izlendi` *(gizli eşya kilidini açar)* | Kamera HUD üstünde `⏪ -4 sn` keçe sürgüsü + 4 sn'lik `Tween` ön-animasyon yolu |
| **`SepetYakala.cs` & `GurultuBari.cs`** | S12 (Bonus Yakalama), S36 (Uyuyan Baba) | `Dokunuldu sepet hepsiTutuldu`<br>`Dokunuldu baba uyandi` *(kaza)* | S36 için kanepede uyuyan baba pozu + baş üstü keçe uyku barı (`0..100`) |

---

## 6. Önerilen Uygulama Sırası (Adım Adım Üretim Planı)

1. **Faz A — 5 Ortak Bileşenin Kurulması:** Yukarıdaki tabloda yer alan `KecePopUp`, `RobotSupurge`, `AkisKonisi`, `KayitGeriSar`, `SepetYakala` ve `GurultuBari` bileşenlerinin `Dokunuldu` olaylarıyla yazılması.
2. **Faz B — İlk 10 Seviye Vitrininin İnşası (S1–S10):** S1 papatya `Tutamak` bağlantısı, S3 helyum balonlu şeker sepeti + makas, S4 sabit kablolu lamba + TV, S5 radyo dansı ve S6 Kaptan Kedi robot süpürge seviyelerinin kurulup telefon testinden geçirilmesi.
3. **Faz C — Mevcut Güçlü Seviyelerin Yeni İndekslere Eşlenmesi:** Zaten çalışan 22 seviyenin (`BolumListesi` üzerinde) yıldız kayıt anahtarları korunarak veya temiz sıfırlamayla yeni sıra numaralarına dizilmesi.
4. **Faz D — Yeni Mekanik Seviyelerinin (S12, S15, S16F-Bant, S18, S21, S27, S29, S36, S37, S40F) Tamamlanması:** Kalan özel seviyelerin sahne kurucuya (`SahneKurucu`) eklenmesi ve `SeviyeTest.cs` ile 1'den 40'a tam geçiş doğrulaması.

