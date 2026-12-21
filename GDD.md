# Mischief at Home — Oyun Tasarım Belgesi (GDD)

> Çalışma adı. Bu belge, tasarım kararlarının tek kaynağıdır. Yeni karar alınınca burası güncellenir.
> **Durum:** 2026-12-13, sıfırdan yeniden yazıldı (kullanıcıyla soru-cevap). Hedef: 10 bölümlük deneme sürümü.

---

## 1. Tek cümle

Çocuk bir yaramazlığa hazırlanır. Oyuncu, odaya yukarıdan bakan **görünmez bir el** olarak eşyaları dokunup sürükler ve felaketi önler. Yanlış hamle komik bir kazaya döner.

## 2. Temel kararlar

| Konu | Karar |
|---|---|
| Platform | Android ve iOS. Deneme önce **yalnız bilgisayarda**, Unity'de dikey pencerede oynanır. |
| Ekran | Dikey, tek elle oynanır. |
| Tür | Bölüm bazlı, casual bulmaca. |
| Çekirdek | **Yaramazlığı engelle.** |
| Oyuncu | Görünmez el. Ebeveyn ya ekranda yoktur ya da arka planda meşguldür (telefonda, yemek yapıyor, uyuyor). |
| Zaman | **Karışık:** çoğu bölüm sıralıdır, çocuk ancak oyuncu bir şey yapınca ilerler. Bazı "acil" bölümler zamanlıdır. |
| Yanlış hamle | Komik kaza, seviye baştan (can yok, bölüm 7). |
| Hedef kitle | **Karma kitle** (2026-12-16): asıl oyuncu 18–45 yetişkin (Brain Test / Tricky Story kitlesi); keçe/bebek teması yüzünden çocuklar da oynayabilir → ilk açılışta tarafsız yaş kapısı. Oyun "çocuklar için" pazarlanmaz. |
| Görsel | Stilize, sevimli aile; sade low-poly oda ve eşyalar; pastel ortam; etkileşimli eşyalar daha canlı renkte; izometrik kamera. Duvar tabloları ve pencere ardındaki manzaralar pastel boya çizim (2026-12-13); pencerelerde kayıt, korniş ve perde. |
| Varlıklar | Ücretsiz paketler (CC0/CC-BY, ticari kullanıma açık: Quaternius, Kenney, Poly Pizza…) ve Blender. Animasyonlar Mixamo. |
| Dil | Altyapı baştan çok dilli. Geliştirme **Türkçe** ilerler; öbür diller sonra Türkçe üzerinden eklenir. |
| İlk hedef | **10 bölümlük deneme sürümü.** Mağaza çıkışı değil, eğlenceli mi diye sınamak için. |

## 3. Oynanış döngüsü

1. **Bölüm açılır.** Kamera odayı gösterir. Çocuk yaramazlığın "niyetini" belli eder: bakar, işaret eder, kıkırdar. Ekranda kısa bir düşünce balonu çıkar (ör. vazonun resmi + yaramaz yüz). Yazı neredeyse yoktur.
2. **Oyuncu odayı inceler.** Eşyalar bölüm başında parlamaz (kullanıcı kararı 2026-12-13): neyle oynanabileceğini oyuncu kendisi keşfeder; takılırsa ipucu düğmesi yardım eder.
3. **Oyuncu hamle yapar.** Dokunur, sürükler, iki eşyayı birleştirir ya da envanterden kullanır.
4. **Çocuk tepki verir:**
   - **Doğru hamle:** çocuğun planı bozulur. Çocuk şaşırır, vazgeçer ya da başka bir şeye yönelir. Çok adımlı bölümde bir sonraki adıma geçilir.
   - **Yanlış hamle:** komik kaza olur (çocuk değil, durum komiktir; kimse zarar görmez) ve bölüm baştan başlar (can yok).
5. **Bölüm biter.** Kısa başarı anı (çocuk masum masum gülümser, ebeveyn hiçbir şeyden habersiz), ardından 1–3 yıldız.

### Bölüm türleri

- **Sıralı (çoğunluk):** çocuk adım adım ilerler, bir adıma ancak oyuncu hamle yapınca geçer. Düşünme süresi sınırsızdır.
- **Zamanlı ("acil", az sayıda):** çocuk hedefe gerçek zamanlı ve yavaşça ilerler. Ekranda süre çubuğu ya da çocuğun hedefe yaklaşması görünür. Gerilim ve komedi için kullanılır.
- **Zincirleme (bazı bölümler; kullanıcı önerisi 2026-12-13):** oyuncunun her hamlesi yeni bir durum ve yeni seçenekler doğurur. Çocuk bir yaramazlıktan engellenince bir sonrakine yönelir (vazo rafa kalkınca sandalyeyi rafa çeker, sandalye alınınca kitaplarla basamak yapar…). Seçenekler dallanabilir: yanlış ama işe yarayan bir seçim de zinciri başka bir yola sokar, sonunda farklı (komik) bir sona varır. Yıldızlar en temiz zinciri bulana verilir. Çözüm yine deterministiktir; ayrıntılar (dal sayısı, kaç farklı son) bölüm tasarımında netleşir.

### Bölüm yapısı (teknik, adım 5 — 2026-12-13)

- **Bölüm verisi** (`BolumVerisi`, `Resources/Bolumler/`): oda prefabı, yerleşimler (ortak prefab + konum + kimlik), çocuğun başlangıcı, **durumlar** ve **kazalar**. Bölüm sırası `Resources/BolumListesi`. **Addressables (Revize 4, 2026-12-20):** oda, yerleşim ve çocuğun elindeki prefab bağlantıları doğrudan referans değil `PrefabRef` (Addressables GUID); açılışta 120 bölümün eşyaları belleğe girmez. Bölüm açılırken yalnız kendi odası ve eşyaları eşzamansız yüklenir (`BolumVarliklari`; menü çıkış animasyonu/geçiş sırasında), yeni bölüm kurulunca öncekinin paketi bırakılır (ortak eşyalar sayımla kalır); bitiş panosunda sonraki bölüm önden yüklenir. Gruplar `Bolum_Odalar`, `Bolum_Esyalar`, `Bolum_Ortak` (ortak model/doku/malzeme; çift kopya yok) menü `Yaramaz/Entegrasyon/Bölüm varlık paketini kur` ile kodla kurulur; yeni seviye/eşya eklenince yeniden çalıştırılır (mağaza derleme aracı da derlemeden önce çalıştırır). Meta Ev ve kaza izleri Resources'ta kalır.
- **Durum:** çocuğun o anki niyeti (balondaki simge) ve yöneldiği nesne. Sıralı durumda çocuk hedefe gider, uzanıp bekler. Zamanlı durumda hedefe verilen sürede varır, varınca kaza olur.
- **Geçiş:** oyuncunun hamlesi (bir eşyayı bir yere koymak, bir şeye dokunmak) bir sonuca bağlanır: sonraki durum (zincir), başarı ya da kaza. Bir durumda birden çok geçiş olabilir; böylece zincirleme ve dallanan bölümler aynı yapıyla yazılır.
- **Yuva:** eşyanın konabileceği yer. Nokta yuvada eşya tam yerine oturur (raf); serbest yuvada bırakıldığı yerde kalır (yer, kanepe). Hiçbir yuvaya uymayan bırakış eşyayı geldiği yere döndürür, ceza yoktur.
- **Kaza:** çocuk koşar, zıplar, eşya fırlayıp keçe parçalarına ayrılır, ekran sarsılır, "Eyvah!" kartı gelir: **Tekrar dene** ya da **Ev**. Can sistemi kapalıyken can gitmez.
- **Yıldız:** çözmek 1 + ipucusuz 1 + **Temiz ev** 1 (bu denemede kaza da kırık da yok); gizli/alternatif çözüm +1 (en çok 3). Bitiş panosunda Temiz ev satırı: "Ev pırıl pırıl!" ya da "Kırılan eşya: N".
- **Kırılma (kullanıcı kararı 2026-12-13):** çözümle ilgisiz eşya kırılırsa (ör. Bölüm 2'de raftaki süs vazo) bölüm bitmez; oda kısa sarsılır, Temiz ev yıldızı gider. Çocuğun hedefi ya da o durumdaki bir geçişin eşyası kırılırsa kaza olur (hedefi kırarak çocuğu vazgeçirmek hile sayılır).
- **Yanlış yer (kullanıcı kararı 2026-12-13):** eşyayı yanlış yere koymak anında kaza değildir. Çocuğun balonu sallanır, çocuk hedefin yeni yerine yönelir; oyuncu eşyayı oradan alıp düzeltebilir. Düzeltmezse çocuk varınca o yere özgü komik kaza olur; donmadayken yanlış yer sonucu hemen oynar (bkz. Donma). Bir durumun geçişi zaten sağlanmışsa (ör. ikinci priz önceden kapatıldı) çocuk o duruma gelince hemen sonuç gelir.
- **Dünya hafızası (2026-12-13):** bölüm her eşyanın son konduğu yeri (yuva, yüksek/alçak, kapalı dolap) ve dokunulan nesnelerin kalıcı durumunu (açık/kapalı, kilit açıldı, doydu) hatırlar. Önceden yapılmış doğru hamle sonraki durumda da sayılır (ör. tabure baştan yükseğe kaldırıldıysa ya da vana erken kapatıldıysa); durum geçişindeki kısa boşlukta yapılan hamle de kaybolmaz. **Erken adım (kullanıcı kararı 2026-12-20):** ileriki bir adımın eylemi sırası gelmeden yapıldıysa sırası gelince yapılmış sayılır, tekrar istenmez. Genel kural (`BolumYoneticisi.HazirGecis`): dokunmanın bıraktığı her durum kalıcıdır, aynı nesneye son dokunuş geçerlidir (TV açılıp kapatıldıysa açık sayılmaz); yalnız anlık gösteriler (baloncuk üfleme, kurmalı araba, müzik kutusu, fıskiye, süpürge kovalaması) kalıcı değildir, onlar da durum geçişinin son 3 sn'sinde yapıldıysa sayılır. Gizli ve bedelli yollar da erken sayılır; ancak gizli yol yalnız oyuncunun kendi hamlesiyle açılır (başlangıçta dolu yuva ya da daha önce reddedilen eşya gizli bitişi kendiliğinden açmaz). İpucu, yapılmış en ileri adımdan sonraki ilk yapılmamış adımı gösterir; TV gibi aç/kapa adımında durumun beklediği hâle bakar. Deneme: `SeviyeTest.RegresyonErken(...)`.
- **Erken doğru eşya (2026-12-13):** sırası gelmemiş doğru eşya kaza değildir: çocuk şaşırır ("?"), yoluna devam eder (ağır çekimdeyse 20 sn yeniden başlar, durum başına bir kez); eşya yerinde kalır ve sırası gelince sayılır. Koridorda kâğıttan önce kalemler, banyoda köpükten önce baloncuk, bahçede çamurlu ayakla paspas.
- **Dokunma kazası da bekler (2026-12-13):** yanlış dokunuş (bahçe kapısını kapatmak) yanlış yer gibi bekler; aynı nesneye yeniden dokunup düzeltmek kazayı siler. Geri alınamayan dokunuşlar (akvaryuma fazla yem) hemen oynar.
- **Erişim kuralı (2026-12-13):** çocuk (1,05 m) uzanınca ~1,25 m'ye yetişir; **1,2 m'nin üstündeki yüzey güvenli**, altındaki her yer (yer, koltuk, masa, sandalye, yatak, dolap üstü) çocuğun eriştiği yerdir. Yuvası olmayan bir yere konan eşya da bu kurala göre "alçak" ya da "yüksek" sayılır; hiçbir yer sessizce yok sayılmaz.
- **Yerine geri koymak hamle değildir (2026-12-13):** eşyayı alıp başladığı yere (30 cm içine) geri bırakmak hiçbir sonuç doğurmaz.
- **Çocuğa ver (2026-12-13):** eşya çocuğun ayağının dibine (~40 cm) bırakılırsa çocuğa verilmiş sayılır (ör. ayıyı ver → çatalı bırakır; vazoyu ver → kaza).
- **Hemen kaza (2026-12-13):** bazı yanlışlar düzeltme payı vermez, sonuç hemen oynar: ağır çekimdeyken her yanlış; yanlış sıra (öbür prizi önce kapatmak → çocuk kendi prizine koşar); kedi bölümünde kediyi çocuğun yetişebileceği yere çekmek. Çocuk yürürken yanlış yere konan eşyaya çocuk yaklaşınca kaza olur (donma olmaz).
- **Her küçük eşya hareket eder;** büyük mobilya (masa, kanepe, dolap) yerinde kalır, çocuğun yolu kapatılamaz.
- **İpucu (tek basış, yazılı; telefon testi 2026-12-13):** bir basışta altta seviyeye/adıma özel yazı çıkar (ör. "Vazoyu duvardaki rafa kaldır."; `IpucuAdim.yazi` / `Durum.ipucuYazisi`), eşya ve gideceği yer parlar, aralarında noktalı yol akar. Bildirim balonu yazıya göre uzar, uzun yazı daha uzun kalır (en çok 7 sn). (Eski kademeli, yazısız ipucu anlaşılmıyordu; kamera o yana bakmıyorsa parlama görünmüyordu; her basış hak yiyor sanılıyordu.) Yeni seviyede her ipucu adımına yazı yazılır.
- **İpucu adımları (2026-12-13):** bir durumun ipucu adım listesidir; tamamlanmamış ilk adım gösterilir (ör. önce mıknatıs kilide, sonra kapak düğmeye). Adım yapılınca parlama söner, sonraki basışta sıradaki adım tam gösterilir (aynı seviyede ücretsiz). Eşya kapalı bir çekmecede, dolapta ya da kutudaysa önce onun kapağı parlar. Seçenekli eşya ("kapak1|kapak2") henüz kullanılmamış olanı gösterir.
- **Bölüm 1 kazaları:** vazo kanepeye → "Kanepe trambolin oldu, vazo uçtu!"; vazo yere → "Vazo top oldu: gol!".
- **Görev yazısı çözümü söylemez** (kullanıcı kararı 2026-12-13): üstteki pano durumu anlatır ("Çocuk vazoya gözünü dikti!"), ne yapılacağını değil.
- **Giriş anı:** bölüm başında kamera çocuk ile hedefin ortasına döner; çocuk hedefe bakıp kıkırdar (balonda hedefin simgesi + "!"), 1,4 sn sonra yola çıkar.
- **Bölüm başlangıç akışı (Revize 4b, 2026-12-20):** her girişte (menü, harita, bitişten DEVAM = doğrudan sonraki bölüm, Tekrar) kısa tam **yükleme ekranı**: duvar kâğıdı üstünde keçe kart (grup renginde "Seviye N" şeridi, bölüm adı, görev simgesi, zıplayan noktalar, her girişte sıradaki ipucu/şakacı cümle); bölüm örtünün arkasında kurulur, en az ~0,7 sn görünür. Gece bölümünde gece görüşü kurulumda açılır (renkli kare yok). Örtü kalkarken tek parazit, kamera biraz geniş açıdan 0,5 sn içeri süzülür (oyuncunun zoom'u değişmez), sol üstte KAYIT rozeti ~1,5 sn "● Seviye N · Bölüm adı" etiketine döner. Plan anında çocuk hedefe uzanınca hedef ~1 sn yumuşak parlar ve plan kartı o an açılır; oyun başlarken kart hafif zıplar ("Hadi!"). Plan anı ekrana dokunarak geçilir; daha önce yıldızla bitirilmiş bölümde kısa (yalnız uzanma). Mola → Baştan ve kazadan sonra Yeniden dene yükleme ekranısız, hızlı. Efekt azaltma açıksa süzülme/eğim azalır, parazit yok.
- **Görev kartı (2026-12-13):** üstteki görev yazısı bölüm başında 5 sn açık kalır, sonra yalnız simgeye küçülür (çocuğun hedefini bu simge gösterir; 2026-12-21'den beri çocuğun başında balon yok, yanıltıcı hedefin asıl hâli de kart yeniden açılarak gösterilir); karta dokununca 3,5 sn yeniden açılır. **Plan değişince (telefon testi 3, 2026-12-14):** zincirde çocuğun hedefi değişince kart yeni hedefin yazısı ve simgesiyle yeniden açılır (ör. "Yem kutusu yok: saksıda solucan arayacak!"), 4,5 sn sonra simgeye küçülür; her zincir durumunun kısa plan yazısı var. Seviye 8 saksı hedefine kendi simgesi (filizli saksı). **2026-12-21 (mobil test, "simetrik değil, üste yakın, yazı küçük"):** kart orta eksende, üst kenarı KAYIT/kamera rozetlerinin altında (üstten 290 birim, güvenli alanın içinde); genişliği yazıya göre (iki yanda eşit 34 birim pay, en çok 952), simge 84, yazı 42 pt (sığmazsa 34'e kadar küçülür, en çok 3 satır, kart yazıya göre uzar). Kadraj dışı sayacı kartın tam açık hâlinin altına yerleşir.
- **Yerine oturma (2026-12-13):** bırakılan eşya yere değince dönmesi çabucak söner; yavaşlamış eşya kabul eden bir yuvanın üstündeyse durmasını beklemeden yerine oturur; 2,5 sn yuvarlanırsa yavaşken durdurulur.
- **En küçük eşya boyu (2026-12-13):** bulmaca eşyasının görünen yüzü en az ~11 cm (küçükse 1,5 kata kadar büyütülür), tutma alanı en az 13 cm.
- **Plan bildirimi (2026-12-13):** zincirde çocuğun planı değişince (`Durum.planYazisi`) altta kısa bildirim çıkar ve balondaki simge yeni hedefi gösterir (ör. tıraş köpüğü seviyesi: köpük kalkınca balonda tabure, "Köpüğe yetişemedi: şimdi tabureyi kapıp tırmanacak!").
- **Kamera çocuğu kadrajda tutar (2026-12-13):** çocuk yürürken görüşün kenarına yaklaşırsa ev kamerası yumuşakça döner ve onu içeri alır (oyuncu kamerayı elle çevirdiyse 2,5 sn bekler). Başarı ve kaza anında çocuk kadrajın ortasına alınır. **Otomatik kamera hiç zoom yapmaz (kullanıcı kuralı 2026-12-13):** yalnız döner; yakınlaştırma yalnız oyuncunun elindedir. Çekmeceden eşya çıkınca kamera çekmeceye döner (zoom değişmez).
- **Elde tutma (2026-12-13):** çocuk elinde bir şey taşırken (çatal) sağ kolu gevşek, ~30° öndedir, parmaklar sapı kavrar. Kollar yalnız kırılacak bir şeye uzanırken öne açılır; priz ve kedi bölümünde eller serbesttir.
- **Düşünce balonu:** küçük keçe bulut (~0,5 m), çocuğun başının yanında; simge, "!" (niyet), "?" (şaşkınlık).
- **Kilitli eşya ve kutular (kullanıcı kararı 2026-12-13):** kutunun içindeki eşya (priz kapağı, oyuncak fare) kutuya dokunup kapak açılmadan alınamaz. Açılınca içindekiler kutudan **havaya fırlar ve kutunun üstünde süzülerek bekler** (hafifçe iner kalkar, parlar); geri düşmez, kutuya girmez, oyuncu havadayken tutar. Kutu açıldıktan sonra ipucu kutuyu değil içindekini gösterir.
- **Bırakma mıknatısı (2026-12-13):** yüksekteki bir yerin (kedi kulesi tepesi, raf, dolap/komodin üstü) kenarında bırakılan eşya, aşağısı boşluğa ya da duvar dibine denk gelse bile o yere çekilir (yatayda ~30 cm, yükseklikte yerin biraz altı ile 80 cm üstü arası). Kenarında duran eşya da o yere konmuş sayılır.
- **Parmak mıknatısı (2026-12-13):** parmak bir eşyaya tam değmese de ~9 mm çevresindeki en yakın sürüklenebilir eşya tutulur. Telefonda tutulan eşya parmağın ~12 mm üstünde taşınır (parmak eşyayı kapatmasın), konacağı yeri gösteren gölge altında kalır.
- **Yaramazlık kütüphanesi (kullanıcı kuralı 2026-12-13):** bölüm fikirleri, çocuk güdüleri, çözüm kalıpları ve testten öğrenilenler `Tasarim/Yaramazlik_Kutuphanesi.md`'de toplanır; her bölüm tasarımında önce o okunur, sonra güncellenir.
- **Bölüm tasarım kuralları (2026-12-13):** duvar etkileşimleri (priz, kapı, raf, tablo) yalnız kameranın gördüğü duvarlara (sağ +x, arka +z) konur; masa/dolap üstü serbest. Çözüm için gereken her eşya açılış görüntüsünde ya da en çok bir kamera çevirişiyle görünür. Her bölümde bir doğru çözüm, en az bir makul ama yanlış seçenek ve bir gizli çözüm; 2–4 çözümü değiştirmeyen fizik oyuncağı (yastık, top, kumanda) önerilir.
- **Yakınlaştırma (kullanıcı 2026-12-13):** bölüm içinde hafif yakınlaştırma 1,0x–2,0x (görüş açısı daralır, kamera yerinde kalır, yumuşak). Unity'de fare tekerleği (bir çentik %10), telefonda iki parmak kıstırma (iki parmak varken çevirme durur; eşya tutarken ikinci parmak kıstırmaz, kamerayı çevirir). Sağ altta ipucu düğmesinin üstündeki boşlukta küçük "1.2x" göstergesi (hiçbir arayüzün üstüne binmez); dokununca 1x'e döner. Bölüm başında 1x.
- **Bölüm sırası (2026-12-13):** vazo → kedi (tek adım) → priz (dokunma + kilitli kutu + zincir); zorluk adım adım artar.
- **Duvar yuvası:** duvardaki hedef (priz). Eşya önüne yavaşça bırakılınca duvara oturur.
- **Hayvanlar:** kedi oyuncak peşindedir (bkz. Kedi); kaza anında tüyleri kabarır, tıslar.

### Ağır çekim (kullanıcı kararı 2026-12-13, ikinci karar: ani donma kötü görünüyordu → 20 sn ağır çekim)

- Çocuk hedefe ≈2,5 m kala **yumuşakça (≈0,8 sn) ağır çekime girer** ve kalan yolu **20 saniyede** alır: ekran solar, kenarlar kararır, bacakları ağır çekimde oynar. Son 5 sn geri sayım (eski usul tık sesiyle) görev kartının altındaki keçe sayaç rozetinde (mobil test 2026-12-21: çocuğun başında balon yok; çocuk kadraj dışındaysa rozette yön oku da çıkar). **Adım animasyonu yürüyüşle aynı oranda yavaşlar** (2026-12-21, "moonwalk" düzeltmesi: eskiden adım hızı en az %30'da tutulduğundan çocuk %2–10 hızla ilerlerken yerinde koşuyordu).
- Dünya yavaşlamaz: fizik, eşyalar, hayvanlar ve oyuncunun eli normal akar; yalnız çocuk yavaşlar. Kamera da normal hızda döner.
- **Sonucu olan hamle** gelince ağır çekim biter ve sonuç oynar: doğru yer → başarı ya da sonraki durum (yeni durumda yeni 20 sn); yanlış yer → hemen o yere özgü kaza. Sonucu olmayan eşyaları oynatmak ağır çekimi bozmaz.
- Çocuk yetişirse (20 sn dolar) durumun kazası olur: vazoyu kapar (çat!), prizde sigorta atar, kedinin kuyruğunu çeker.
- Ağır çekimden önce (çocuk yürürken) yanlış yere konan eşya düzeltilebilir; düzeltilmezse çocuk ona varınca kaza olur.
- Kollar yalnız kırılacak bir şeye (vazo) uzanırken öne açılır; priz ve kedide eller serbest, çatal elde.

### Kedi: oyuncak peşinde (kullanıcı kararı 2026-12-13)

- Kedi bölüm mekaniğinin parçasıdır. Oyuncu bir **oyuncağı** (yün yumağı, ipli fare) bir yere koyunca kedi ona **koşar**; oyuncak yüksekteyse dibinden **sıçrar**. Tek sıçrayışta en çok 0,9 m çıkar; daha yükseğe **ara basamaktan** (ör. kedi kulesinin alt katı) iki sıçrayışla çıkar.
- Sıçrayış hissi: çömelme (gövde basılır) → kavisli uçuş (gerilir) → konuşta yaylanma + yumuşak pati sesi. Poz animasyonu yok (model yalnız yürüme/boşta); his ölçek ve kavisten gelir.
- Varınca oyuncağa döner, patiyle hafifçe atılır, miyavlar; yerdeyse oyuncağı hafifçe iter. Küçük yüksek yüzeyde (kule tepesi, komodin) yüzeyin ortasına, yüzü kameraya dönük konar ve oyuncağı patisiyle önüne çeker (gövdesi boşlukta kalmaz).
- Kaza anında tıslar, tüyleri kabarır, birkaç tüy uçuşur (kırılma efekti/çatırtı yok).
- Çocuk kediyi izler: kedi çocuğun yetişebildiği yere (yer, halı, yatak, komodin, sandalye, kulenin alt katı, çocuğun dibi) giderse hemen kaza; yetişemediği yere (kedi kulesinin tepesi 1,5 m; çocuk uzanınca ~1,25 m) giderse çocuk aşağıda el sallar, başarı.

### Gerçek fizik (kullanıcı kararı 2026-12-13)

- Sahnedeki her nesnenin katı bir gövdesi var; hiçbir şeyin içinden geçilemez.
- **Büyük mobilya** (masa, kanepe, raf) sabit ama katı. **Küçük eşya ve oyuncaklar** (vazo, küp, top, balon, yastık) gerçek fizikle hareket eder: itilir, düşer, yuvarlanır, seker. Balon gibi hafif eşyalar süzülür.
- **Tutma:** tutulan eşya fizikle taşınır; yoldaki eşyaları iter, duvardan geçmez.
- **Bırakma:** eşya gerçekten düşer. Nokta yuvanın (raf) üstünde bırakılırsa hafifçe ortalanıp oraya iner. Bırakıldığı yerde kalır, eski yerine dönmez.
- **Fırlatma:** parmağın hızı eşyaya geçer; hızlı bırakılan eşya fırlar. Kısa dokunuş eşyayı hoplatır (balon havalanıp geri süzülür).
- **Kırılgan eşya** (vazo, tabak) sert çarpınca kırılır. Çözümle ilgiliyse kaza, değilse hasar (Temiz ev yıldızı gider; bkz. Kırılma).
- **Çocuk** büyük mobilyanın etrafından dolaşır (yol bulma), yolundaki küçük eşyaları tekmeler.
- Bulmaca yine öğrenilebilir kalır: çözümü belirleyen şey eşyanın nereye konduğudur; fizik bunu yalnız doğal ve eğlenceli kılar.

### Etkileşimler

| Etkileşim | Ne yapar | Örnek |
|---|---|---|
| Dokun | Aç/kapa, yak/söndür, çal | Televizyonu açıp dikkat dağıtmak |
| Sürükle | Eşyayı taşı | Vazoyu yüksek rafa koymak |
| Birleştir | İki eşyayı birleştir | Bant + priz kapağı |
| Envanter | Eşyayı al, sonra uygun yerde kullan | Kurabiyeyi alıp köpeğe vermek |
| Aç/ara (dokun) | Çekmece kayar, dolap/sigorta kapağı menteşeden döner; içindekiler kapalıyken alınamaz, çekmeceyle birlikte kayar. Çekmece açılınca içindekiler havaya kalkıp mobilyanın üstünde, kameraya doğru süzülerek bekler (ekranda hep görünür, oradan tutulur; birden çoksa yan yana); kamera o an çekmeceye döner ve ~5 sn çocuk takibine geçmez. Dolap kapağı kameradan uzağa açılır: menteşe kameranın tarafındaysa açılırken karşı kenara alınır, kapak içeriyi örtmez (kullanıcı kuralı 2026-12-13) | Kilitli çekmecede priz kapakları |
| Kaldır (sürükle) | Yastık/minder kaldırılır, altında bir şey çıkar | Yastık altında anahtar, kumanda |
| Anahtar → kilit | Anahtar kilit deliğine sürüklenir, döner, kilit açılır ve kapak/çekmece kendiliğinden açılır; kilitliyken dokunmak takırdatır, kilit halkası parlar | Oyuncak sandığı |
| Birleştir (pil) | Pil kumandanın pil yerine bırakılınca içine girer; pilsiz kumanda boş tıklar | Pil + kumanda → TV |
| Yakın görünüm | Küçük düğmeli kutu (sigorta) açılınca kamera ona döner (yakınlaşmaz; 2026-12-13) | Ana şalter |
| Çocuğa ver → gidip alır | Gizli çözüm eşyası (ayı, kaşık, ipli fare) çocuğa verilince ya da yoluna konunca başarı hemen gelmez: çocuk "?" der, çatalı bırakır, eşyaya koşar, alır (büyükse kucaklar), kameraya dönüp kıkırdar; başarı o an. Verilen eşya artık geri alınamaz (kullanıcı kararı 2026-12-13). Alma her eşyada aynı ortak mekanikle olur: gövde hazır Mixamo kliplerinden (büyük eşya: Picking Up → Box Idle ile kucak; küçük eşya yerde: Lifting ile alıp bakar; yüksekte: Picking Up Object), eller IK ile o eşyanın kendi sınırlarındaki tutuş noktalarına oturur (`SurukleEsya.tutus`: Otomatik/TekEl/Kucak; `Cocuk.Al`, `CocukElleri`). Yeni eşya için ayar gerekmez | Ayıya sarılmak |
| Keçe pop-up (2026-12-15) | Alete dokununca oyun durur, ortada keçe yakın-plan pencere açılır: **Kes** (makası kesikli çizgide kaydır, kırt-kırt + titreşim), **Bant** (koli bandını soldan sağa çek), **Kadran** (ibreyi kilit dilimine çevir), **Dolum** (basılı tut, yeşil bantta bırak; taşarsa başarısız). `KecePopUp`, `PopUpTetik` | Makas → balonlu sepet uçar |
| Dinamik joystick (2026-12-15) | Robot süpürgeye dokununca sürüş açılır; ekranın alt yarısında başparmağın bastığı yerde keçe joystick belirir. Üst yarı serbest kalır (bu arada eşya verilebilir). Kırıntıları süpürür, kedi yanından geçince üstüne biner. `RobotSupurge`, `Kirinti` | Un yığınlarını süpür |
| Basılı tut-nişan al (2026-12-15) | Saç kurutma (hava) ve bahçe hortumu (kavisli su) basılı tutulur, parmak nişanı gösterir; hedefte yeterince tutulunca tetiklenir. `AkisKonisi`, `AkisHedefi` | Baloncuk halkasına üfle |
| Geri sarma (2026-12-15, 2026-12-16 telefon testi) | Bölüm başında 4 saniyelik geçmiş kayıt oynar ve **kendiliğinden kapanmaz**: bant sürüklenerek ileri/geri sarılır, Oynat/Durdur, CANLI ile çıkılır; sol alttaki "KAYDI İZLE" ile yeniden açılır. Kedi yürüyerek gelir (adımı yola kilitli), anahtarı çizmenin İÇİNE düşürür; anahtar canlıda görünmez, oyuncu çizmeye dokununca çıkar. `KayitGeriSar` | Çizmedeki anahtar |
| Sepetle yakala (2026-12-15) | Bonus: çocuğun fırlattığı eşyaları parmakla sağa-sola kaydırılan sepetle havada tut. `SepetYakala` | Oyuncak yağmuru |
| Gürültü barı (2026-12-15) | Uyuyan babanın üstünde 0–100 bar; sert zemine/sandığa konan gürültülü eşya doldurur, minder yalıtır, müzik kutusu düşürür; dolunca baba uyanır. `GurultuBari` | Gece salonu |
| Yarı doğru çözüm | Çözer ama bedeli var: ev kararır, Temiz ev yıldızı gider, bitişte "Ev karanlıkta kaldı!" | Şalteri indirmek |

**Sürükleme önde kalır (kullanıcı kuralı 2026-12-13):** tutulan eşya parmağın altındaki nesnenin hep önünde, kamera ile arasında durur (dolap önü, sandık yanı; parmak ışını boyunca yüzeyden geri çekilir). Yolu bir mobilyanın yan yüzü keserse hemen, başka türlü takılırsa ~0,2 sn sonra önüne atlar; bırakıldığı an hâlâ arkada kalmışsa parmağın gösterdiği yere geçer.

**Modelin kendi minderi (kullanıcı kuralı 2026-12-13):** mobilya modelinde zaten olan minder/yastık ayrıca eklenmez; modelden ayrılıp taşınabilir eşya yapılır (kanepenin iki mavi minderi, koltuğun minderi, yatağın yastığı). Başta modeldeki gibi yaslanık ve sabit durur, tutulunca serbest kalır.

**Çocuğa verme (kullanıcı isteği 2026-12-13):** herhangi bir eşya sürüklenirken çocuğun üstüne (ya da dibine) gelince kilide yaklaşan anahtar gibi tepki verir: eşya hafif zıplar + tık, çocuk almak için kollarını uzatır, balonu sallanır. Bırakınca eşya kendiliğinden çocuğun önüne süzülür ve "çocuğa verildi" sayılır; parmak çocuktan ayrılınca kollar iner.

**Dünya haritası (kullanıcı kararı 2026-12-13):** OYNA (ve Bölümler) → harita. Dünya ("Yaramaz Ev") → bölümler → her bölümde seviyeler. Bölümler alt alta keçe kartlar; kartın başında o bölümde kazanılan yıldız (x/en çok). Seviyeler zikzak noktalı yol üstünde yuvarlak keçe düğmeler (numara + altında 3 yıldız). Açılan en son seviye nabız atar, üstünde ok zıplar; kilitliler soluk, dokununca sallanır. Harita açılınca 1. bölümden başlar, en son açılan seviyeye yumuşakça kayar. Seviye bitince sonraki açılır (eski seviyeyi tekrar oynamak ilerlemeyi geri almaz). Ev düğmeleri (durdur, bitiş, kaza) haritaya döner. **Dünya 1 = 5 bölüm × 8 = 40 seviye** (Günaydın, Öğle Telaşı, Misafir Geliyor, Bahçe Günü, Uyku Vakti; 2026-12-14 hepsi kuruldu); Dünya 2–4 "Yakında". **Dünya adları (kullanıcı kararı 2026-12-20, "Macera bölümü" tarzı):** 1 "Ev Macerası", 2 "Büyük Kaçış", 3 "Kumsal Firarı" (EN: Home Mischief / Great Escape / Beach Getaway); haritanın üstündeki dünya sekmelerinde yazar (`harita.d1..d3`). Sıra testere dişi zorluk eğrisiyle (her bölüm finalde tepe, ardından nefes seviyesi; yeni fiil önce kolay seviyede). Ayrıntı ve tablo: `Tasarim/Dunya1_Plani.md`, seviye belgeleri `Tasarim/Seviyeler/`. Ekranda "Bölüm n" yerine artık "Seviye n". **Mobil test 2026-12-21:** alttaki dünya rafının kartları rafın dikişli keçesinin içinde kesilir (yumuşak kenarlı maske; yandaki kartlar rafın dışına taşmaz). Bütün seviyeler bitince "sıradaki" oku, nabız ve "Sıradakine dön" düğmesi çıkmaz. Rafta 4. kart **"Dünya 4 · Yakında…"** (kilitli, gri; adı/teması yer tutucu): dokununca ya da rafı kaydırınca sisli önizleme + tabela "Bu dünya yakında geliyor!", altında 121–160 düğümleri soluk ve dokunulmaz; seviyesi olmadığı için "yeni dünya açıldı" kutlaması tetiklenmez. Seviyeleri gelince yer tutucu gruplar (`harita.yakinda`) gerçek adlarıyla değiştirilir.

**Keşif ve bulmaca katmanı (kullanıcı kuralı 2026-12-13):** her bölümde en az bir arama ve mümkünse bir bulmaca adımı; mantık çerçevesi içinde (bir şey neden kilitli/saklı, cevabı olmalı). Fikir havuzu: `Tasarim/Yaramazlik_Kutuphanesi.md` bölüm 6. Mobilyalar şimdilik oyunun ahşap kutu tarzıyla kodla kurulu (KayKit'te ayrı çekmeceli/kapaklı model yok).

Her bölüm hepsini kullanmaz. Yeni etkileşim ilk çıktığı bölümde oynanarak öğretilir; uzun eğitim ekranı yoktur.

### Çocuk davranışı

Çözümü etkileyen davranışlar **deterministiktir**: her denemede aynı çalışır, oyuncu çözümü öğrenebilir. Yalnız süs hareketleri (kıpırdanma, kıkırdama) rastgeledir.

## 4. Mizah

- **Fiziksel:** abartılı ama zararsız kazalar (un patlaması, köpüklü banyo taşması, kedinin tüyleri diken diken).
- **Durumsal:** her ebeveynin tanıdığı anlar (duvara ruj, prize çatal, köpeğe ojeyle süs).
- **Tepki:** çocuğun masum yüzü, ebeveynin hiçbir şeyden haberi olmaması.
- **Sınır:** şiddet yok, çocuk asla gerçekten incinmez. Kaza komik ve sevimli kalır.
- **Anne yakalar (kaza sonu, 2026-12-16, kullanıcı kararı):** kazadan ~0,65 sn sonra anne kadrajın kenarından girer (şaşırır ya da kızgınca parmakla gösterir, sonra kızgın bekler; Mixamo), çocuk ona döner ve irkilir (balonsuz). Görüntü güvenlik kamerasından değil, göz hizasındaki **sinematik omuz çekimine** kesilir (anne önde kenarda, çocuk ve dağınıklık karşıda); kaza fotoğrafı/albüm karesi bu kameradan çekilir (paylaş düğmesinin karesi). Uygun yer bulunamazsa eski yakın plan. Anne ve kamera seviye altında kurulur, pano kapanınca kalkar (`AnneYakalar.cs`). Sırada: kaza türüne göre annenin küçük tepkileri, paylaş düğmesi.
- **GEÇİCİ — Test: her şeyi sıfırla (2026-12-16, kullanıcı isteği):** Ayarlar'da sürüm yazısının altında; iki dokunuşla bütün kaydı, ayarları, albüm dosyalarını ve bulut kaydını silip uygulamayı kapatır (ilk kurulum gibi). **Mağazaya çıkmadan önce kaldırılır:** `OyunAkisi.TestSifirla.cs` ve `AyarlariAc` içindeki `TestSifirlaKur()` satırı.
- **Paylaş (2026-12-16, kullanıcı kararı: polaroid kart):** kaza fotoğrafının sol üst köşesindeki [Paylaş] düğmesi dikey (1080×1350) polaroid kart üretir: sinematik fotoğrafın büyük hâli, kaza türüne göre komik başlık (`PaylasimKarti.Baslik`), kırmızı "YAKALANDI!" mühürü, altta oyun adı + "Sen de dene!". Sistem paylaşım menüsü NativeShare ile açılır; metne Android'de Play Store bağlantısı eklenir (iOS bağlantısı App Store kimliği belli olunca). Yeni kaza türüne başlık da eklenir.
- **Kadraj kuralı (2026-12-16, kullanıcı):** anne ve çocuk her zaman aynı karede, başlar kesilmez, anne çocuğu örtmez. Kamera adayları iki başın tepesi + gövdeler payla sığacak açıyla seçilir (ekran dikeyse de); fotoğraf anında kadraj yatay fotoğraf oranına yeniden sığdırılır. Çocuk yüksekteyse (yatak) anne altındaki zemine durur. Uygun kadraj yoksa sinematik yerine eski yakın plan kullanılır. Yakalanınca çocuk anneye döner ve surat asar (Somurt).
- **Çocuğun üstündeki iz (2026-12-16, kullanıcı kararı; onay bekliyor):** kazadan sonra çocuğun üstünde yaptığı yaramazlığın gerçekçi ve komik izi kalır (`CocukIzi.cs`): un → bembeyaz, göz çevresi temiz; pudra → pembe yüz; ruj → yüzde/elde ruj, elde ruj; köpük → başta/omuzda köpük; su → sırılsıklam, damlalar; çamur → leke; minder → saçta tüy; kırılma → elde parça; buhar → is + buhar; sigorta → diken diken saç, is, duman; kedi → kedi tüyü. **Varsayılan iz yok (mobil test 2026-12-21, kullanıcı kararı "yalnız kazaya uygun iz"):** türü eşyadan çıkmayan kaza (Toz) çocuğa iz bırakmaz; yazısı açıkça bir izi anlatan kazalar `CocukIzi.IzTuru` tablosunda elle eşleşir ("bölüm/kaza kimliği" → un, çamur, su, köpük, krema, tüy, yem), kırılmada genel gri toz katı kalktı. Leke/renk çocuk ağının bölge maskeli kopyasıyla (`CocukIzMesh`, `CocukIzi.shader`; menü Yaramaz/Kur/Çocuk kaza izi ağı), nesneler kemiğe takılır; seviye temizlenince kalkar. **2026-12-18 (Entegrasyon Aşama 3):** köpük, minder tüyü, kedi tüyü, ruj, kırık parça Blender modelleri (`Resources/Karakter/KazaIzi/`, kodlu yedekli); yeni türler: abajur (lamba kazası → başta abajur şapka), rulo (tuvalet kâğıdı sargısı + elde boş rulo), yem (elde ters yem kutusu), krema (kek/kurabiye kazası → saçta krema + elde kurabiye); her birinin paylaşım kartı başlığı var.
  - **KURAL (2026-12-21):** yeni kazanın yazısı bir iz anlatıyorsa (un, çamur, ıslanma, köpük, krema…) ve türü eşyadan çıkmıyorsa `CocukIzi.IzTuru` tablosuna eklenir; uygun iz yoksa çocuk temiz kalır.
  - **KURAL:** oyuna yeni bir kaza türü (`KazaHissi.Tur`) eklenince çocuğun üstündeki izi de `CocukIzi.Uygula`'ya eklenir ve onaya ss ile sunulur.

## 5. Karakterler

- **Çocuk (ana karakter):** 4–5 yaşında, meraklı, yaramaz ama sevimli. Yüz ifadesi okunaklı: niyet, şaşkınlık, kıkırdama, mızmızlanma.
  - **Model (kullanıcı seçimi 2026-12-13):** Sketchfab "Kid-character-fully-rigged" (Guilherme Navarro, CC-BY): karpuz desenli pijamalı, stilize çocuk. Blender'da sadeleştirildi (görünmeyen parçalar atıldı, gövde azaltıldı, ~38 bin üçgen), boy 1,05 m, Humanoid iskelet. Hareketler Mixamo: boşta, yürüme, koşma, uzanma, zıplama, gülme, şaşırma.
  - **Açık konu — yaş ilerlemesi:** çocuğun yaşı bölümlerle ilerleyebilir (ör. ilk bölümlerde 1 yaş, sonra büyür; sahnelere göre değişir). Kullanıcı "sonra konuşuruz" dedi; şimdilik tek model (4–5 yaş).

### Ölçek (kullanıcı kuralı 2026-12-13: önce oran-orantı)
1 birim = 1 metre. Her nesne gerçek ölçüsüyle kurulur; yeni nesne eklenince bu tabloya yazılır.
**Büyük boy kuralı (kullanıcı 2026-12-13):** taşınan eşyanın gerçek dünyada büyük boyu varsa o boy seçilir (mobilde rahat tutulsun): dev oyuncak ayı, kalın yumak, tüm prizi örten kapak vb. Gerçekte olmayan boya büyütülmez.

| Nesne | Ölçü | Not |
|---|---|---|
| Çocuk | boy 1,05 m | 4–5 yaş; kolları kaldırınca ~1,25 m'ye yetişir |
| Salon | 5 × 5 m, tavan 2,7 m | kamera tavan köşesinde (2,5 m) |
| Kapı | 0,9 × 2,0 m, kol 1,0 m | |
| Pencere | 1,4 × 1,2 m, eşik 0,9 m | arka duvarın sağında (tablo ile çakışmasın) |
| Halı | 2,4 × 1,6 m | KayKit çizgili halı |
| Masa | 0,72 × 0,72 m, üst 0,72 m | KayKit; çocuğun göğsü, uzanınca yetişir |
| Kanepe | 2,1 × 1,12 m, oturak 0,35 m, arkalık 0,86 m | KayKit; çocuk tırmanabilir |
| Koltuk | 1,26 × 1,12 m, yükseklik 0,86 m | süs |
| Ayaklı lamba | 1,64 m | süs, sol arka köşe |
| Çekmeceli dolap | 1,02 × 0,5 m, yükseklik 0,91 m | süs, sağ duvar |
| Tablo | 1,0 × 0,6 m, ortası 1,45 m | kanepenin üstünde |
| Duvar rafı | 0,8 × 0,28 m düz tahta, raf yüzeyi ~1,46 m | Kenarsız tek tahta, dayanaklar altta (eski KayKit rafının yan çıkıntıları vazoya yer bırakmıyordu, 2026-12-13); bir ucunda KayKit kitaplar (0,31 m), kalan ~0,45 m boş; çocuk yetişemez (güvenli yer) |
| Saksıda kaktüs | 0,28 m | henüz yerleştirilmedi (prefab hazır) |
| Vazo | 0,35 m (çiçekle ~0,48 m) | tutma alanı biraz geniş (parmak ıskalamasın) |
| Oyuncak küp | 0,18 m | |
| Priz | plaka 8,2 × 8,2 cm, yerden 0,3 m | Türkiye'deki prizler gibi alçakta; çocuğun eli rahat yetişir |
| Priz kapağı | 8,5 × 8,5 cm (prizin tamamını örten büyük tip), iki pimli | kapak kutusunda (24 × 16 cm) dolabın üstünde |
| Çatal | 19 cm | çocuğun sağ elinde |
| Oyuncak ayı | 0,45 m (büyük boy) | koltukta, yüzü kameraya |
| Kanepe yastığı | 45 × 34 cm | Bölüm 1, kanepede iki tane; fırlatılır, kırılmaz |
| TV kumandası | 21 cm | Bölüm 1, masada; kırılmaz |
| Masa lambası (taşınır) | 0,39 m, seramik | Bölüm 2 (çocuk odası) komodinde; düşerse kırılır (Temiz ev gider) |
| Çocuk odası | 4 × 4 m, tavan 2,7 m | kamera tavan köşesinde (2,45 m) |
| Tek kişilik yatak | 1,12 × 2,1 m, şilte üstü 0,35 m | KayKit |
| Oval halı | 1,8 × 1,2 m | KayKit |
| Komodin | 0,45 m küp | KayKit; üstünde masa lambası (0,39 m, kırılabilir) ve yün yumağı |
| Yün yumağı | çap 15 cm (kalın yumak) | yuvarlanır |
| Oyuncak sandığı | 0,5 × 0,32 m, yükseklik 0,32 m | içinde peluş oyuncak fare (18 cm) |
| Kedi tırmalama kulesi | 1,5 m; alt kat 0,72 m, minderli tepe 1,5 m (62 × 50 cm, büyük boy kedi yatağı) | çocuk odası arka duvar; tepesi kedinin güvenli yeri |
| Kedi | 0,45 m (burun–kuyruk kökü) | "cat animation" (blam, CC-BY); gerçek klipler: boşta, yürü, koş, zıpla (yukarı sıçrayışta), pati (yerdeki oyuncağa), otur, yalan, uyu |

- **Anne ve baba:** arka planda meşgul. Yalnız bazı bölümlerde görünür.
- **Evcil hayvan (kedi ya da köpek):** hem yaramazlığın kurbanı hem çözümün parçası olabilir.
- İsimler daha sonra belirlenecek. GDD'deki "oyuncu ismi değiştirebilir" fikri sonraya bırakıldı.

## 6. Deneme sürümü: 10 bölüm taslağı

> **2026-12-15:** Dünya 1'in 40 seviyesi sıfırdan yeniden yazıldı; tek geçerli kaynak kökteki `Dunya1_40Bolum_YeniPlan.md` (bu bölüm ve `Tasarim/` altındaki eski bölüm belgeleri yalnız prefab/sistem adları için başvuru). Eski 40 seviye `yedek/eski-40-seviye` dalında ve `eski-40-seviye` etiketinde.
>
> **Uygulanan sıra (2026-12-15, `Yaramaz/Yeni Plan · 40 bölümü kur`, `SahneKurucu.YeniPlan*.cs`).** Yeni mekanikli 10 seviye sıfırdan kuruldu (`Yp*`), 5 seviye yeni araçla güncellendi (`Yp16/26/37/38/40`), kalanı mevcut seviyelerden plana uyanlar:
> 1 Bolum01 · 2 Bolum03 · **3 Uçan Şeker Sepeti** (makas, kes pop-up'ı) · 4 Sv02 · 5 Sv10 · **6 Un Fırtınası** (robot süpürge joystick'i, gizli Kaptan Kedi) · 7 Bolum04 · 8 Bolum02 ·
> 9 Bolum07 · **10 Köpük Sakal ve Rüzgâr** (saç kurutma, hava akışı) · 11 Yn10_Araba · **12 Oyuncak Yağmuru** (Altın Bonus, sepetle yakala) · 13 Yn13_Kapi · 14 Yn12_Hediye · **15 Delilleri Karart** (anne 18 sn, robot + peçete) · **16** kavanoz + koli bandı pop-up'ı ·
> 17 Sv18 · **18 Kayıp Anahtar** (GERİ SAR kaydı, sarı çizme) · 19 Sv12 · 20 Bolum08 · **21 Çamaşır Makinesi** (kapak + kadran pop-up'ı) · 22 Sv21 · 23 Sv23 · 24 Sv24 ·
> 25 Sv26 · **26** köpük banyosu (Bonus) + saç kurutma · **27 Hortum Nişancısı** (su akışı, dalda top → çamur → temiz; açık kapı tuzağı) · 28 Yn28_Ucurtma · **29 Meyve Suyu Sebili** (dolum pop-up'ı, gizli kedi maması) · 30 Yn30_Izler (Ters Gün) · 31 Sv20 · 32 Sv32 ·
> 33 Sv33 · 34 Sv38 · 35 Sv34 · **36 Babayı Uyandırma** (gürültü barı) · **37** gece sütü + termos dolumu · **38** gece banyosu + gizli havlu · 39 Sv39 · **40 Final** (koli bandı + geri sarma + çizme). Bölüm 5 (33–40) gece.
> İlerleme bir kez sıfırlanır (`kayit.surum` = 2).

Tek ev, tek aile. Kullanıcı seçip değiştirecek; çözümler deneme sırasında netleşir.

| # | Oda | Yaramazlık | Örnek çözüm | Tür | Öğrettiği |
|---|---|---|---|---|---|
| 1 | Salon | Çocuk sehpadaki vazoya koşuyor (yaklaşınca 20 sn ağır çekim) | Vazoyu yüksek rafa sürükle ya da kapaklı dolaba koyup kapağı kapat (çocuk kilidi). Yanlış: kanepe, yer, dolabın üstü (çocuk uzanıp yetişir), açık dolap (kapatmazsan çocuk gidip alır). Gizli: yastığın altındaki kumandaya TV sehpası çekmecesindeki pili tak, kumandaya dokun → TV açılır, çocuk çizgi filme koşar | Sıralı | Sürükleme |
| 2 | Çocuk odası | Halıda keyif yapan kediye sinsice yaklaşıyor (yaklaşınca 20 sn ağır çekim) | Kural: kedi oyuncağın peşinden, çocuk kedinin peşinden gider. Doğru: yumağı (ya da fareyi) kedi kulesinin tepesine koy → kedi alt kattan sıçrayıp tepeye çıkar, çocuk yetişemez. Yanlış (hemen kaza): yer, halı, yatak, komodin (lamba devrilir), sandalye/alt kat, çocuğun dibi. Gizli: oyuncak sandığı kilitli; anahtar yatağın yastığının altında → sandığı aç, havada süzülen ipli fareyi doğrudan çocuğa ver → çocuk ipi sallar, kedi peşinde: kuyruk çekmek yerine birlikte oynarlar | Sıralı | Hayvanı yönlendirme |
| 3 | Salon | Elinde çatalla prize gidiyor; iki priz var (yaklaşınca 20 sn ağır çekim) | Priz kapakları çekmeceli dolabın kilitli üst çekmecesinde; anahtar kanepe yastığının altında (öbür yastığın altı boş). Anahtarı kilide sürükle, çekmece açılır, kapakları al; önce çocuğun gittiği prizi kapat, çocuk öbürüne yönelir, onu da kapat. Yanlış (hemen kaza): önce öbür prizi kapatmak → çocuk kendi prizine koşar, sigorta atar, ev kararır. Gizli: oyuncak ayıyı yere indir ya da doğrudan çocuğa ver (koltukta yer değiştirmek ya da yerine geri koymak sayılmaz) → çatalı bırakıp ayıya sarılır; ya da orta çekmecedeki plastik kaşığı çocuğa ver (takas). Ters köşe (yarı doğru): sigorta kutusunu aç, ana şalteri indir → elektrik yok, ama ev kararır (Temiz ev yıldızı gider) | Zincirleme | Dokunma + sürükleme + sıra |
| 4 | Koridor | Annenin rujuyla koridor duvarına resim yapmaya gidiyor (yaklaşınca 20 sn ağır çekim) | 2 adım: konsolun alt çekmecesindeki resim defterini çocuğun çizeceği duvara as (çocuk kâğıda yönelir, yeni ağır çekim), sonra sırt çantasındaki boya kalemlerini çocuğa ver → ruju bırakır. Erken kalem kaza değil: çocuk şaşırır, kalemler bekler, kâğıt asılınca alır. Yanlış (hemen kaza): annenin el çantası (pudra bulutu), ev anahtarı (dış kapıya koşar). Gizli: ayakkabılık üstündeki kutudan annenin topukluları → çocuğa ver. Ayrıntı: Tasarim/Seviyeler/Seviye04_Koridor.md | Sıralı, 2 adım | Değiştirme + keşif |
| 5 | Mutfak | Rafta un var: tabureyi rafın dibine sürüklüyor (son 1,3 m'de 20 sn ağır çekim) | Tabureyi buzdolabının üstüne, bir rafa ya da kilitli dolaba kaldır; ya da unu buzdolabına/kilitli dolaba kaldır. Yanlış: tabureyi tezgâha, dolap üstüne, masaya koymak; unu alçağa indirmek. Gizli: çekmecedeki kar küresini çocuğa ver ya da domates zamanlayıcıya dokun (zil: "kurabiyeler hazır"). Ayrıntı: Seviye05_Mutfak.md | Zamanlı | İlk zamanlı bölüm |
| 6 | Banyo | Babası gibi tıraş olmak için lavabodaki tıraş köpüğüne gidiyor | 2 adım: köpüğü yükseğe kaldır (aynalı dolap, küvet üstü raf) → çocuk tabureye yönelir; dolaptaki baloncuk şişesine paspasın altındaki çubuğu tak (birleştirme), şişeyi çocuğa ver (erken verilen baloncuk kaza değil, çocuk şaşırır, köpük kalkınca sayılır). Tabureyi yükseğe kaldırmak da çözer (5. seviyenin kuralı). Gizli: köpük daha tezgâhtayken hazır şişeye dokunup baloncuk üfle. Ters köşe: ışığı söndür (çocuk kaçar, ev kararır). Ayrıntı: Seviye06_Banyo.md | Zincirleme, 2 adım | Birleştirme |
| 7 | Bahçe | Çamur birikintisinden çıkmış, holdeki halıya koşuyor | 2 adım: saksının altındaki musluk kolunu musluğa tak → fıskiye döner, çocuk suda zıplar, çamur akar; ıslak ayakla eve koşarken paspası kapının önüne koy. Gizli: çamaşır sepetindeki havluyu ıslak çocuğa ver. Yanlış: sudan önce paspas (kızak), çamurluya havlu, kapıyı kapatmak. Ayrıntı: Seviye07_Bahce.md | Sıralı, 2 adım | Çok adımlı + birleştirme |
| 8 | Salon | Balıkları beslemek için koca yem kutusunu akvaryuma boşaltacak | Dolaptaki haftalık yemliği akvaryum kapağına koy; duvardaki yem çizelgesinde bugünün rengini bul (ilk tiksiz kare), o bölmeyi aç. Kutuyu kaldırırsan çocuk saksıda solucan arar. Gizli: akvaryum ışığını söndür, balıklar uyur. Yanlış: yanlış bölme (çift öğün), kutuyu alçağa koymak, yemliği çocuğa vermek. Ayrıntı: Seviye08_Salon.md | Zamanlı | Gözlem bulmacası |
| 9 | Mutfak | Kurabiye operasyonu: kavanoz → tabure → ocak düğmeleri | 3 adımlı zincir; kavanozu kilitli dolaba kapatırsan tabure adımı atlanır. Düğme kapağı mıknatıs kilitli çekmecede, mıknatıs anahtar buzdolabındaki süs mıknatıslarının arasında. Ters köşe: gaz vanasını kapatmak. Gizli: ekmek kutusundaki kurabiye adamı çocuğa ver (her adımda geçer). Ayrıntı: Seviye09_Mutfak.md | Zincirleme, 3 adım | Bileşik + keşif |
| 10 | Çocuk odası (final) | Uyku vakti firarı: üç plan sırayla | 1) kurabiye kutusunu kulenin tepesine ya da kapalı dolaba kaldır; 2) kuledeki anahtarı pencere kolunun kilidine tak; 3) dolaptaki pili yastık altındaki fenere tak, fenere dokun → çocuk feneri alıp sarılır. Gizli (her planda): pili duvar saatine tak, saati 9'a getir → çocuk esneyip yatar. Tek pil var: fenere mi saate mi? Ayrıntı: Seviye10_Final.md | Karışık, 3 adım | Final |

Her bölümde en az bir **gizli etkileşim** ya da alternatif çözüm olabilir. Bunlar yıldız ve koleksiyon katkısı sağlar, zorunlu değildir.

## 7. Can sistemi — YOK (kullanıcı kararı 2026-12-16)

Oyunda can yok: kaza yalnız seviyeyi baştan başlatır, beklemek ya da ödemek gerekmez. Ekonominin tek kaldıracı **ipucu** (bölüm 8). Kodda `OyunAkisi.canSistemi` bayrağı ve kalp rozetleri duruyor (kapalı); açılmayacak.

**İpucu dağılımı (2026-12-16, kullanıcı kararı "daha sıkı"):** gelirler: başlangıç 3, ilk ipucusuz bitiriş +1 (elde **5**'ten azsa; eskiden 9), bonus seviye +1, sandık **+1** (6, 21, sonra her 15 yıldız; eskiden +2), takvim haftada **10** (1·1·1·1·2·1·3; eskiden 1·1·2·1·2·2·5 = 14). Benzetim (40 seviye, 4000 oyuncu):

| Oyuncu seviyelerin kaçında takılıyor | Her gün oynuyor: 40. seviyede elde | Takvimsiz: elde | Takvimsiz: ipucusuz kaldığı an |
|---|---|---|---|
| %30 | 14 (eskiden 27) | 7 (14) | 0 |
| %50 | 8 (19) | 5 (10) | 0,7 (0,2) |
| %70 | 4 (11) | 2 (4) | 7 (4) |

Kolay giden oyuncu yine rahat; çok takılan ve takvimi açmayan oyuncu birkaç kez ipucusuz kalır (reklam +1 ya da dükkân).

## 8. Yıldız, ipucu, ödül

- **Yıldız (1–3):**
  - Çözmek.
  - İpucu kullanmamak.
  - Temiz ev: kaza ve kırık olmadan çözmek.
  - Gizli etkileşim ya da alternatif çözüm bulmak.
  - Yalnız zamanlı bölümlerde süre.
- **İpucu (tek basış, 2026-12-13):** seviyeye özel yazı + eşya ve gideceği yer parlar, aralarında noktalı yol. Çok adımlı seviyede adım yapılınca sıradaki adım gösterilir.

  Oyuncu ipucu almadan da her bölümü çözebilir.
- **İpucu ekonomisi (2026-12-13):** sayı cihazda kayıtlı (başlangıç 3; ipucusuz bitiriş ödülü elde 5 olana dek, 2026-12-16). Bir seviyede yalnız bir ipucu harcanır (ilk dokunuşta 1 düşer); aynı denemede sonraki adımlar ve tekrar basışlar ücretsiz. İpucusuz bitirilen her seviye **yalnız ilk kez** +1 ipucu (kullanıcı kararı 2026-12-14; tekrar oynamak vermez). **Aynı seviyenin denemeleri (denetim 2026-12-14):** Baştan ya da kazadan sonra Tekrar ipucuyu sıfırlamaz: seviye bitene ya da başka seviye başlayana kadar "ipucu kullanıldı" kalır (ipucusuz yıldızı, +1 ödülü ve sıralamanın +50'si gelmez); ipucu o seviye için bir kez ödenir, yeniden başlatınca yeniden göstermek bedava. **Bonus seviyeler (2026-12-14, kullanıcı kararı):** ilk bitirişte ayrıca +1 ipucu (üst sınırı aşabilir); bitiş panosunda "Bonus ödülü: +1 ipucu!" ışıltıyla görünür. İlerlemeyi sıfırla tek seferlik ödülleri (bonus ödülü, ilk ipucusuz bitiriş, açılmış sandıklar) **sıfırlamaz** (denetim 2026-12-14: sıfırlayıp yeniden toplanamaz). Bonus bitişi daha coşkulu: şerit altın "Bonus!", konfeti iki kat ve iki alt köşeden de fışkırır, yıldızlar oturunca bir tur döner ve parlar, yıldızlardan sonra ikinci konfeti dalgası ve şerit sallanır. Bonus görev yazıları "Bonus! … biri yeter!" diye başlar (birden çok doğru yol olduğu söylenir). Bitince bildirim: "İpucun kalmadı! İpucu kullanmadan ilk kez bitirdiğin her seviye +1 ipucu verir." (dükkân bilgi satırı da aynı). Tekrar oynayıp yıldız artmazsa ödül rozeti görünmez.
- **Koleksiyon:** aile fotoğrafları, oyuncaklar, dekorasyon. Bulmacayı kolaylaştırmaz.

- **Titreşim (dokunsal tepki, 2026-12-13):** iOS Taptic Engine (kendi eklentimiz `Assets/Plugins/iOS/Titresim.mm`), Android hazır titreşim efektleri. Ayarlar'da "Titreşim: Açık/Kapalı" (varsayılan açık); reklam sırasında titreşim yok; art arda gelenler seyreltilir. Olaylar:
  | An | Titreşim |
  |---|---|
  | Arayüz düğmesi | seçim tıkı |
  | Eşyayı tutma | hafif (yumuşak) |
  | Eşya çocuğun üstüne geldi | seçim tıkı |
  | Dünyadaki eşyaya dokunma (düğme, kapak, çekmece) | hafif |
  | Yuvaya oturma | orta, tok |
  | Oyuncunun bıraktığı/fırlattığı eşyanın çarpması (3 sn içinde) | hıza göre hafif/orta |
  | Kilitli şey, kilitli seviye, ipucu yok | uyarı |
  | Eşya kırıldı | sert |
  | Çözümle ilgisiz kırık (Temiz ev gitti) | uyarı |
  | Kaza ekranı | hata (üç vuruş) |
  | Seviye başarısı | başarı; bitiş panosunda her yıldızda artan orta tık |

- **Analitik olayları (2026-12-16, Firebase, kişisel veri yok):** level_start, level_end, kaza, level_quit (bitmeden menü/haritaya dönüş: süre, kaza), hint_used (seviye, kalan), rewarded_offer / rewarded_complete / rewarded_fail (yer: ipucu, dukkan, takvim2x, telafi, sandik2x, devam, atla), interstitial_shown, shop_opened (seviye/menu), iap_click / iap_success / iap_fail (ürün), chest_open, daily_gift (gün, ödül, kat). `Analiz.cs`.

## 9. Gelir — karar 2026-12-13

- **Reklam ağı:** Google AdMob (`Reklam.cs` kural/sıklık/izin; ağ `ReklamAgi.cs` arayüzünün arkasında, mediation tek satırla takılır — 2026-12-16). **Yaş kapısı (2026-12-16, `YasKapisi.cs`):** ilk açılışta, reklam başlamadan bir kez doğum yılı (tarafsız: bu yıldan başlar; kaydırma çarkı: parmakla sürüklenir, savrulunca ataletle akıp en yakın yıla oturur, her yılda tık + hafif titreşim; TAMAM yıl değişince açılır). 13 altı → AdMob çocuk işareti (kişiselleştirilmemiş, en çok G reyting), UMP yaş altı etiketi, Firebase kişiselleştirilmiş reklam sinyali kapalı; 13+ → kişiselleştirilmiş, en çok T. Yıl yalnız cihazda; analitiğe yalnız "13 altı mı" bayrağı gider. Mediation (AppLovin MAX / LevelPlay) soft launch sonrası, günlük ~5–10 bin oyuncuda. Avrupa'da izin formu (Google UMP) menü gelince sorulur. Ayarlar'da iki ayrı satır (mağaza denetimi 2026-12-14): **Gizlilik politikası** her zaman politika sayfasını açar; **Reklam izinleri** yalnız izin formu gereken bölgede görünür ve Google'ın izin seçeneklerini açar (görünür satırlar panoda eşit aralıkla ortalanır). iOS izleme izni (ATT) açıklaması GoogleMobileAdsSettings'te; ATT penceresini UMP gösterir. Uygulama gizlilik bildirimi `Assets/Plugins/iOS/PrivacyInfo.xcprivacy` (derlemede ana hedefe konur).
- **Ödüllü reklam (isteğe bağlı):** ipucu bitince ipucu düğmesine dokunmak sorar, 4 sn içinde ikinci dokunuş kısa reklamı oynatır → +1 ipucu, ipucu hemen verilir. Reklam hazır değilse eski "ipucun kalmadı" bildirimi.
- **Ek ödüllü yerleşimler (2026-12-16, öneriler kararı; hepsi isteğe bağlı, yalnız reklam hazırsa, ortak keçe teklif kartı `TeklifKarti.cs`: yeşil "Reklam izle", "Hayır, teşekkürler", birkaç saniyede kendiliğinden kapanan çubuk):**
  - **+10 sn devam:** ağır çekim süresi ya da anne sayacı kazayla bitecekken (Seviye 4'ten itibaren, deneme başına bir kez) oyun durur, teklif gelir; kabulde çocuk hedefin dibinde 10 sn daha ağır çekimde kalır / anne 10 sn gecikir.
  - **Seviyeyi geç:** aynı seviyede 3+ kazadan sonra kaza panosunda mavi "Reklam izle, seviyeyi geç" (bedava ipucu satırının yerinde). Geçilen seviye 1 yıldız; ipucusuz ödülü ve yıldızı yok.
  - **Sandık 2 katı:** yıldız sandığı açıldıktan sonra "Sandığı 2 katına çıkar!" → +1 ipucu daha.
- **Geçiş reklamı (seyrek):** yalnız bitiş ekranından sonra (Devam ya da Ev'e dönüş), çözüm anını asla bölmez. 4. seviyeden önce yok; en az 3 seviyede bir ve 2 dakikada bir.
- **Uygulama içi satın alma:** RevenueCat (`Magaza.cs`; Adena Baby ile aynı panel). Şimdilik tek ürün **"Reklamları kaldır"** (Meta Ev ile yıldız paketleri eklenecek, `Tasarim/Meta_Ev_Plani.md`) (ömür boyu, kimlik `com.mekansuzgames.mischiefathome.reklamsiz`, RevenueCat yetkisi `reklamsiz`). Geçiş reklamlarını kapatır; ödüllü reklam isteğe bağlı kalır. Ayarlar'da fiyatlı satır + "Satın alımları geri yükle".
- Reklam gösterilirken ses ve oyun durur; arka plana geçiş mola panosunu açmaz.
- **Bağlılık ve gelir eklentileri (kullanıcı kararı 2026-12-14; diğerleri — kozmetik, etkinlik, seviye atlama — şimdilik yok; paylaşım: kaza paylaşım kartı ve Meta Ev oda kartpostalı):**
  - **Günlük Hediye takvimi (7 gün):** ödüller 1·1·1·1·2·1·3 ipucu (2026-12-16; eskiden 1·1·2·1·2·2·5). Her gün bir kutu; kaçırılan gün takvimi sıfırlamaz. Meta Ev gelince 7. gün ipucu yerine +3 harcanabilir yıldız (2 katında 6). "Yumuşak yol": kaçırılan gün (en çok 2) reklam izlenerek geri alınır. Bugünkü kutu "Reklam izle, 2 katı al" ile iki kat alınabilir. Menüde Günlük düğmesinde kırmızı "!" noktası. Takvim günde bir kez menüye gelince kendiliğinden açılır.
  - **Yıldız sandığı:** ilki 6, sonra 21 ve her 15 yıldızda bir sandık, +1 ipucu (Meta Ev gelince +2 harcanabilir yıldız da) (2026-12-16; eskiden +2). Menüdeki Sandık düğmesinde ilerleme rozeti ("7/15"); dolu değilken dokununca sallanır ve kalan yıldızı söyler.
  - **İpucu dükkânı:** ipucu bitince ipucu düğmesi dükkânı açar (seviye içinde oyun durur). Reklam izle +1; paketler 5 / 15 ("Popüler") / 40 ("En avantajlı") ipucu.
  - **Başlangıç paketi:** 8 seviye bitince ya da ipucu ilk kez bitince görünür (2026-12-16; eskiden 2. oyun günü), ilk gösterilişten 72 saat; 10 ipucu + reklamsız oyun, tek seferlik. Menü köşesinde eğik "Teklif!" rozeti ve geri sayım; ilk kez bir kez kendiliğinden açılır.
  - **Puan isteği:** hemen çıkmaz — en az 8. seviye geçilmiş, en az 2 farklı günde oynanmış ve 3 yıldızlı bir bitişten sonra haritaya dönünce, ömürde bir kez. "Çok sevdim!" mağaza puanlamasını açar (iOS kendi penceresi), "Pek değil" teşekkür eder.
  - **Kendiliğinden açılma sırası:** puan > başlangıç paketi (ilk kez) > takvim (günde bir); menüye her gelişte en çok biri.
  - **Mağaza ürünleri (kullanıcı kurar):** RevenueCat offering paketleri `ipucu5`, `ipucu15`, `ipucu40`, `baslangic` (başlangıç paketi `reklamsiz` yetkisine de bağlı); App Store Connect ve Play Console'da aynı ürünler.
  - **Yıldız paketi (Meta Ev, kullanıcı kararı 2026-12-20):** tüketilir ürünler `yildiz_10`, `yildiz_30`, `yildiz_80` (RevenueCat paket kimliği ya da mağaza kimliğinin sonu bu adlarla eşleşir; fiyat mağazadan, yokken "—"). Evim'de sağ üstteki yıldız sayacına (köşesinde turuncu "+") dokununca ipucu dükkânı panosu **yıldız kipinde** açılır: başlık "Yıldız", "Yıldızın: N", reklam satırı Evim'in günlük +2★ hakkını kullanır, 3 paket satırı 10/30/80★. Yıldız yetmeyince sayaçtaki "+" zıplar (pano kendiliğinden açılmaz). Yıldızı `Magaza` verir (`Ev.YildizEkle`, kaynak `iap`; alım sırasında uygulama kapansa da müşteri bilgisinden tamamlanır). Analitik: her tamamlanan alımda `iap_purchase` (urun, tur ipucu/yildiz, adet, fiyat) — `iap_click`/`iap_success`/`iap_fail` sürer. Editörde mağaza yok: alım sahte başarıyla döner (deneme). **2026-12-21 (mobil test):** ana ekranın ve Bölümler ekranının sağ üstündeki yıldız sayacı da (köşesinde aynı turuncu "+") aynı yıldız dükkânını açar; üç sayaç da **harcanabilir yıldızı** (kazanılan + alınan − Evim'de harcanan) gösterir — eskiden ana ekran/Bölümler toplam kazanılan yıldızı gösteriyordu. Dükkân durumları: teklifler yüklenirken fiyat "…", alınamadıysa "—" ve alt satırda bağlantı uyarısı (dükkân her açılışta yeniden ister); alım sürerken o satırda "…" ve ikinci dokunuş yok sayılır; iptalde sessiz, başka hatada panoda "Satın alma tamamlanamadı…" (`magaza.alimOlmadi`) ve satır sallanır. Alım ya da reklam tamamlanınca pano kapanır, yıldızlar ekranın ortasından görünen sayaca uçar (en çok 10 yıldız), her varışta sayı artar, sayaç zıplar, tık sesi yükselir. Analitik kaynak: `ev` / `yildiz_menu` / `yildiz_harita`.
- **Pano tasarımları — tur7 ekranlar, dördünde A (kullanıcı seçimi 2026-12-14, `OyunAkisi.PanoCanli.cs`):**
  - **Saat hilesine karşı (denetim 2026-12-14):** takvim kutusu yalnız son alınan günden kesin sonraki bir günde açılır; görülen en ileri gün saklanır, saat geri alındıysa hiçbir şey alınamaz ve kaçırılan gün doğmaz. Başlangıç paketinin 72 saati görülen en ileri ana göre sayılır (saat geri alınınca uzamaz).
  - **Ödenmiş ipucu kaybolmaz (denetim 2026-12-14):** her ürünün verilen alım sayısı cihazda tutulur; RevenueCat müşteri bilgisi (açılış, alım, geri yükleme) gelince mağazadaki alım sayısıyla karşılaştırılır, eksik alımın ipucusu verilir (+N bildirimi). Cihazdaki ilk bilgi taban sayılır: yeniden kurulumda tüketilmiş ipuçları geri gelmez. Başlangıç paketi tüketilmez; ipucusu cihaz başına bir kez. Reklamsız: çevrimiçi bilgide yetki de reklamsız/başlangıç alımı da yoksa geri alınır (iade); çevrimdışıyken dokunulmaz.
  - **Takvim "Kutu takvim, damgalı":** kutular sırayla belirir; bugünün kutusunun arkasında turuncu ışık halkası atar, kutu nabız atar ve arada sallanır; kaçırılan günün mor video rozeti zıplar; 7. gün pırıldar. Ödül açılışı kapanınca alınan güne tik mühür gibi "gümm" diye basılır (pano sarsılır, tahta sesi, titreşim).
  - **Dükkân "Satırlar, salınan etiket":** satırlar sırayla iki yandan kayarak gelir, fiyat çipleri pıt diye belirir (tık sesleri yükselir); "Popüler"/"En avantajlı" etiketleri iki iple asılı, "En avantajlı" düşüp sallanır; ipucu bittiyse başlıktaki ampul soluk ve arada titrer.
  - **Başlangıç paketi "Hediye kutusu açılır":** menü rozeti çiviye iple asılı sallanır. Pano açılınca arkasında ışınlar döner, fiyonklu kutunun kapağı fırlar, iki eşya kartı (10 ipucu · reklamsız) iki yana zıplar, "Tek seferlik fırsat!" mühür gibi basılır; kalan süre dönen karolarla (değişen rakam takvim yaprağı gibi döner; son bir saatte her saniye hafif tık).
  - **Puan "Atan kalp, duygulu yüz":** keçe kalbin yüzü var, "lüp-düp" atar, iki yanından küçük kalpler yükselir; "Çok sevdim!"de yüzü güler, kalpler patlar (konfeti ve ödül sesi); "Pek değil"de yüzü üzülür, kalp sarkar (yumuşak ret sesi); kısa tepkiden sonra pano kapanır.
- **Ödül açılışı — tur7 · A "Dokun, sars, patlat" (kullanıcı seçimi 2026-12-14, `KutuAcilisi.cs`):** sandık, takvim hediyesi ve satın alım teşekkürü aynı sahneyle açılır. Ekran kararır, başlık eğik gelip oturur, kutu (sandık ya da fiyonklu hediye kutusu) yukarıdan düşer, yere çarpınca ezilip yaylanır, toz kalkar. "Dokun! (3)" ve sallanan el; her dokunuşta kutu daha sert sarsılır, kapak aralığından sızan ışık güçlenir, keçe kırıntıları saçılır, ses perdesi yükselir. Son dokunuşta kapak yay çizip uçar, arkada ışınlar döner, parıltı patlar, konfeti; ampuller yay çizerek çıkar ve sağ üstteki ipucu sayacına uçar, her varışta sayı tıklayarak artar. "+N ipucu" ve "Harika!". Sandık/takvim 3 dokunuş, satın alım 1. İpucu açılış başlamadan hesaba yazılır (uygulama kapansa kaybolmaz). Her an sesli ve titreşimli (kural: ekran hiçbir yerde sessiz kalmaz).
- **Haftalık sıralama — tur8 (kullanıcı kararı 2026-12-14, `Siralama.cs`, `OyunAkisi.Siralama.cs`):** sunucu yok; iOS'ta **Game Center** (kendi eklentimiz `Assets/Plugins/iOS/Siralama.mm`, iOS 14 GameKit), Android'de **Google Play Games** (resmî eklenti v2.3.0, `Assets/GooglePlayGames`). Editörde sahte verilerle çalışır.
  - **Puan (A · Haftalık puan):** her bitiş = yıldız × 100 + ipucusuzsa 50 + hız payı (en çok 50). Hız payı bölümün kendi hedefine göre: hedefte ya da altında 50, hedefin iki katında 0, arası doğrusal. **Hedef her bölümde ayrı** (kullanıcı: "hepsine sabit 40 sn saçma"): `BolumVerisi.hizHedef` elle verilebilir; 0 ise çözüm adımlarından otomatik = 8 sn + adım başına 7 sn + zamanlı adımlarda bekleme süresinin yarısı (şu an 15–36 sn). Süre yalnız oyun oynanırken sayılır, **gerçek zamanla** (ağır çekim süreyi kısaltmaz; mola, dükkân/reklam ve uygulamanın arka planda kaldığı süre sayılmaz; denetim 2026-12-14). Her bölüm haftada yalnız **en iyi** puanıyla sayılır; tekrar oynamak yalnız farkı ekler. Haftalık toplam saklanmaz, her seferinde bölümlerin haftalık en iyilerinden toplanır (her biri 0–400'e kırpılır, en çok seviye sayısı × 400; denetim 2026-12-14) ve gönderilir; bağlantı yoksa bekletilir, açılışta/öne gelişte gönderilir.
  - **Hafta:** pazar 00:00 Pasifik saatinde sıfırlanır (Play Games'in sabit haftası; Game Center tablosu da aynı ana ayarlanır).
  - **Menü girişi (A · Sol üstte kupa rozeti):** sağ üstteki yıldız sayacının aynası (aynı ölçü, aynı kenar boşluğu), "#12" ya da "#—". Sıra yükselince rozet zıplar, yeşil ok fırlar, sesli. Can sistemi açıksa kalplerin altına iner.
  - **Ekran (B · Küçük kart + resmî pencere):** "Haftalık Sıralama" panosu: kiremit madalyonda "SIRAN 12", "Herkes arasında · N puan", "Yeni hafta: 2g 14s", oyuncunun iki üstü ve iki altı (5 satır, kendi satırı turuncu, satırlar sırayla sağdan kayar, tık sesleri), "N puan daha: bir sıra yukarı" (birinciyse "Bu haftanın en yaramazı sensin!"), "Tümünü gör" Game Center / Play Games penceresini açar. Girişsiz: "Giriş yap"; yükleniyor / bağlantı yok / bu hafta puan yok durumları.
  - **Bölüm sonu şeridi:** yıldızlardan sonra kahve şerit: kupa + "+240 haftalık puan" sayarak artar (tık sesleri), sonra "· sıran 15 → 12" ve yeşil ok fırlar. Geçemediyse "Bu haftaki en iyin: X · bu sefer Y"; girişsizse "sıralama için giriş yap"; gönderilemediyse "bağlanınca gönderilir".
  - **Mağazada kullanıcı kurar:** App Store Connect → Game Center açılır, **tekrarlayan** sıralama tablosu `haftalik_puan` (tam sayı, büyükten küçüğe, başlangıç pazar 08:00 UTC, süre 1 hafta). Play Console → Play Games Services yapılandırması, sıralama tablosu (tam sayı, büyükten küçüğe), verdiği kimlik `Siralama.AndroidKimlik`'e, uygulama kimliği Window → Google Play Games → Setup'a girilir; girilmezse Android'de rozet gizli kalır.
- Sonra: özel dünyalar. Ödeme ana ilerlemeyi kilitlemez.

## 10. Kayıt ve çevrimdışı

- **Kayıt güvenliği (denetim 2026-12-14):** sayı yazıları bozuksa 0 sayılır (TryParse); sıralamada oyuncu adları biçim etiketi taşıyamaz, baş harfler emojiyi bölmez. Bölüm sonu ve kaza sonrası geçişler gerçek zamanla işler; dokunma kilitliyken ya da bitiş panosu gelmek üzereyken uygulama arka plana gitse de mola açılmaz (iOS'ta donup kalma düzeltildi). Android geri tuşu bitiş panosunda Ev düğmesiyle aynı yoldan gider (seyrek geçiş reklamı dahil).
- **Deneme sürümü:** yerel kayıt (bölüm, yıldız, ayarlar). Kuruldu 2026-12-13: son bölüm ve her bölümün en iyi yıldızı (PlayerPrefs); yıldız toplamı en iyi sonuçlardan hesaplanır, tekrar oynamak yalnız artışı ekler.
- **Son ürün:**
  - Bulmacalar internetsiz oynanır.
  - Reklam ve mağaza internet ister.
  - Bulut kayıt ve hesap bağlama sonraya bırakıldı.

## 11. Dil

- Ekranda görünen bütün metinler dil tablosundan gelir; kod içine metin gömülmez.
- **Diller (kullanıcı kararı 2026-12-14): 11 dil** — Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, Portekizce (Brezilya), Endonezce, Rusça, Japonca, Korece, Basitleştirilmiş Çince. Seçim benzer bulmaca oyunlarının (Brain Out vb.) büyük mobil pazarlarına göre; İtalyanca yerine Endonezce. İlk açılışta cihazın dili (destekleniyorsa), yoksa İngilizce; Ayarlar'daki Dil düğmesi dokundukça sıradaki dile geçer, her dil kendi adıyla yazılır. Tablo `Assets/_Oyun/Resources/Dil/Arayuz.csv` (anahtar + 11 sütun), kendi küçük sistemimiz (`Dil.cs`; Unity Localization kullanılmıyor). Koddan güncelleme: `python -I Araclar/Dil/dil_cikar.py`; çeviriler Haiku ajanlarıyla (`Araclar/Dil/ceviri_paket.py cikar/aktar`), yedek: `dil_google.py`. Baloo yalnız Latin harfli: Rusça/Japonca/Korece/Çince için Noto Sans (OFL) yedek atlası `Yaramaz/Dil yazı tiplerini üret` ile tablodaki harflerden üretilir (`Resources/Fontlar/Dil_<kod>`), yalnız o dil seçilince yüklenir. İngilizcede çocuk cinsiyetsiz anılır ("the kid").
- Oyunda yazı az tutulur, anlatım görseldir (düşünce balonu, ikon, yüz ifadesi).
- Arayüz uzun metne uyar, taşma olmaz.

## 12. Teknik

- **Motor:** Unity 6000.3.28f1, URP (mobil ve PC işleme ayarları), Input System. Hedef platform Android, deneme editörde dikey pencerede.
- **iOS yalnız iPhone (kullanıcı kararı 2026-12-14):** iPad desteği kapalı (Player Settings → Target Device: iPhone Only).
- **Derleme (2026-12-14):** her Android AAB derlemesinde sürüm kodu kendiliğinden bir artar (`DerlemeAraci`). Play Games'in Nearby bağımlılığı kaldırıldı. Android küçültme (minify) kapalı: RevenueCat ve Play Games için ProGuard kuralları doğrulanmadan açılmaz. iOS CI artık ekibin bütün sertifikalarını silmez; yalnız o çalıştırmanın ürettiklerini siler.
- **Tek oyun sahnesi + bölüm verisi:**
  - Her bölüm bir `ScriptableObject` (BolumTanimi). İçinde şunlar tanımlanır:
    - oda seti
    - karakterler
    - eşyalar ve başlangıç yerleri
    - çocuğun adımları (sıralı/zamanlı)
    - doğru ve yanlış hamleler
    - kaza sonuçları
    - ipucu adımları
    - yıldız ölçütleri
    - metin anahtarları
  - Bölümler için ayrı sahne kurulmaz.
- **Etkileşim sistemi:** dokun, sürükle, birleştir, envanter. Ortak bileşenler kullanılır; bölüm verisiyle bağlanır.
- **Sürükleme kuralı (kullanıcı kararı 2026-12-13):** yüzey takibi — tutulan eşya parmağın altındaki yüzeyin üstünde durur (yer, masa, raf); duvara gelince duvarın önünde o yükseklikte havada kalır; odadan çıkmaz. Altındaki gölge "bırakınca buraya konur" der. Sürüklerken hiçbir yere yapışmaz; yalnız bırakıldığı anda konacağı yer doğruysa oturur, değilse eski yerine döner (oyuncu yeri kendisi bulur).
- **Çocuk davranışı:** adım tabanlı, deterministik durum makinesi. Zamanlı bölümde hareket süresi veriyle belirlenir.
- **Gerçekçi çocuk hareketi (revize 3, 2026-12-20):** yürüyüş/koşu yumuşak kalkar ve frenler (toplam süre aynı kalır: plan zamanlaması ve kaza anı değişmez; tepe hız ortalamanın en çok 1,25 katı), köşeler yay çizerek dönülür (yay köşeyi en çok 8 cm keser), yola 120°'den az sapmayla yay çizerek, daha fazlasıyla yerinde ayakla dönüp çıkılır; gövde hıza bağlı dönüş hızıyla yola döner. Dönüşe doğru yatma, koşu ve hızlanmada öne, frende geriye eğilme; durunca yay gibi hafif aşıp oturur (omurga kemiklerinde, LateUpdate). Önce baş döner (yolun ilerisine / dönüş hedefine bakar), gövde izler. Yürü ve Koş durumları Hiz parametreli karışım ağacıdır (boşta → yürü → koş); adım hızı gerçek hıza eşlenir (kayma azalır). Uzanırken el IK ile eşyaya uzanır; ayak IK basamak/eşik yüksekliğine oturur (seyrek ışın); boşta hafif nefes ve ağırlık salınımı. Bütün ayarlar `Cocuk` bileşeninde **Hareket profili** (`HareketProfili`, `Kod/Dunya/Cocuk.Hareket.cs`); karışım ağacı `Yaramaz → Çocuk hız karışımını kur`. **Dönüş klipleri (2026-12-20):** karışım ağacı 2B (Hiz × DonusAcisi): yürürken/koşarken dönüşte Mixamo *Walking Left Turn* / *Running Right Turn* (öbür yön aynası, In Place) adım açısını ve koşuda içe yatmayı verir; gövdeyi yine kod döndürür (kök dönüşü atılır), koşu dönüş klibinin yatması kod yatmasından düşülür (`klipYatmaPayi`). Yerinde 90°/180° dönüş klipleri (DonSol/DonSag/Don180) zaten var.
- **Performans:** düşük-orta telefon. Az ışık, birleştirilmiş statik oda, sınırlı animasyon, gereksiz her-kare güncellemesi yok.
- **Ses:** dünya sesleri kaynağından (3B, izometrik kamerada hafif), arayüz ve müzik 2B.
- **Ayak sesleri (2026-12-16):** çocuğun adımı ayağının yere bastığı anda çalar (ayak kemiğinin en alt noktası; koşu, sinsi yürüyüş, ağır çekim ve yerinde dönüşte 2-3 yumuşak adım). Zemine göre klip: halı/paspas/yolluk halı, salon/çocuk odası/koridor ahşap parke, mutfak ve banyo fayans (beton sesi), bahçe çim, bahçedeki basamak taşları ve eşik taş; **kum (2026-12-20):** Dünya 3 plaj avlusu ve bahçedeki kum havuzu yumuşak, hışırtılı kum adımı (4 çeşit, betikle sentez `Araclar/Ses/kum_adim_uret.py`, yalnız kuma basınca yüklenir); iskele tahtası ahşap, veranda çim. Zemin seviye kurulurken oda türünden ve halıların sınırından bir kez çıkarılır (ışın yok). Telefonda duyulsun diye yürüyüş 0,65, koşu 0,8, sinsi 0,3; oda ölçeğinde özel sönüm (13 m), perde %±8 oynar, aynı klip art arda çalmaz, ağır çekimde kalınlaşır. Annenin kapıdaki adımları ahşap.
- **Bahçe çalıları (2026-12-16):** bölüm verisinde `caliBoyu` (1 = şablon). Seviye 9'da 0,5: kamera köşesindeki sol ve ön çalılar alçalır ve dışarı itilir, kamera eve dönünce kadrajı örtmez; öbür bahçe seviyeleri değişmez.

## 12a. Arayüz (UI/UX) — karar 2026-12-13

**Telefon testi sonrası tasarım seçimleri (2026-12-14, taslaklar `Tasarim/UI_Taslaklar/tur4/`):**
- **Ana menü — "Pano ve pencere":** üstte keçe logo panosu, altında uygulama ikonundaki odaya açılan dikişli pencere (logo ile OYNA arasını doldurur, resim kırpılarak kaplar; "SALON · KAM 1" rozeti), altta nabız atan OYNA, yuvarlak Bölümler ve Ayarlar.
- **Ana menü (2026-12-14, tur6 · A):** OYNA doğrudan sıradaki seviyeyi başlatır (altında "Seviye N"; hepsi bitince "Hepsi bitti!" ve harita); altta dört yuvarlak düğme: Bölümler (harita), Günlük (takvim), Sandık (ilerleme rozetli), Ayarlar. Günlük not yok, yalnız takvim.
- **Pano açılışları (2026-12-14):** her pano hafif eğik gelip yerine oturur, içindekiler sırayla yaylanarak belirir, keçe kayma sesiyle; kapanış da sesli. Takvim kutuları belirirken tık sesi yükselir, alınabilir gün varsa ışıltı. Puan panosunda kalp atar.
- **Mola:** ortada keçe pano, içerik alt çekmece düzeninde: büyük DEVAM; Baştan, Ana Menü, Harita, Ayarlar kare düğmeleri (çıkış düğmesi yok: iOS uygulaması kendini kapatmaz); Ses ve Müzik için yazılı açma-kapama anahtarı.
- **Takma ve taşıma kolaylığı (telefon testi 3, 2026-12-14):** eşyayı kabul eden nokta yuva (şişe ağzı, pil yeri, kilit, priz, musluk, duvar yuvası) ekranda parmak ucu kadar (~1,1 cm) yakınsa eşya onun üstüne kayar, zıplar, tıklar, titreşir; bırakınca takılır (arada kapalı kapak varsa yakalamaz). Eşyayla kapalı dolap/çekmece üstünde 0,5 sn beklenince kendiliğinden açılır (kilitliyse açılmaz). Eşya hiçbir mobilyanın altına/kenarına uzun takılmaz: yol kesilince beklemeden parmağın gösterdiği yüzeye (açık dolabın içi dahil) geçer.
- **Çocuğa verme — ayak dibinde halka (mobil test 2026-12-21; eski "Ver!" konuşma balonu kalktı, çocuğun başında hiç balon yok):** eşya çocuğun üstüne gelince ayaklarının dibinde yere yatık, yumuşak nabız atan turuncu keçe halka belirir; bırakınca eşya ayağının dibine iner. **İstediği eşyaysa** (o anki planında çocuğa verilmesinin bir sonucu varsa) halka genişleyip söner, yıldız saçılır; **istemediği eşyaysa** halka kızarıp "hayır" der gibi yana sallanır, çocuk eşyaya bakıp "ıh-ıh" der, başını sallar ve eşyayı iki eliyle sağa ya da sola fırlatır (kırılmaz). Taşırken eşya çocuğun ayağına yapışmaz, dolap önündeki gibi parmağı izleyerek çocuğun gövdesinin önünde gezer (telefon testi 3, 2026-12-14).
- **Takma yerleri — "Tak!" balonu (kullanıcı isteği 2026-12-14, kontrol standardı):** pil yeri (TV kumandası, el feneri, duvar saati), kilit ve anahtar delikleri, anahtar askısı, priz, şişe ağzı, musluk kolu yeri, ocak düğmesi, fener kapağı — tutulan HER eşya bunların üstüne gelince çocuğa verir gibi aynı halka yuvanın çevresinde açılır (2026-12-21'den beri yazısız). Doğru eşya yakalanıp yerine kayar, bırakınca takılır (halka genişler, yıldız saçılır, titreşim); yanlış eşyada halka kızarıp sallanır, eşya yanına seker (kırılmaz). Yakalama alanı ekranda 1,6 kat geniş (telefonda kolay). Yuva alanı: `verBalonu`.
- **Seviye haritası — tur5 · A2 "Yamalı zemin + yol başı madalyonu":** oda adı yazılmaz; her grup ayrı desenli kumaş yaması (ekose, puantiye, çizgili; dikişli kenar), yolu grubun yıldızını gösteren keçe madalyondan başlar (yakında: kilit); yol kenarında düğme, yumak, makara, küçük yama süsleri. Yol yukarıdan aşağı iner. **Özel düğümler ve 3B yıldız (2026-12-14):** oyundaki bütün yıldızlar (harita, madalyon, üst sayaç, bitiş panosu, ödül rozeti, "Ver!" rozeti) tek parlak altın 3B yıldız resmi (`yildiz3B`): iki yüzlü kollar, koyu kenar, beyaz parlama, ışıltı, gölge; kazanılmamış yıldız soluk. **Bonus** seviye altın hediye kutusu (köşeli keçe, çapraz kırmızı kurdele, tepede fiyonk, numara ortada krem etikette); **Ters Gün** seviyesi yeşil, tepesinde kalp rozeti. Süsler tepede ortada (düğüm simetrik). Seviye verisinde `ozel` alanı (Normal/TersGun/Bonus).
- **Nefes seviyeleri:** **Ters Gün:** çocuk yaramazlık değil iyilik yapmak ister (anneye resim, kek, çiçek sulama); oyuncu onu engellemez, ona yardım eder (balon yeşil, kalpli). **Bonus:** kolay, birkaç doğru yolu olan seviye; biri yeter, gizli yolları keşfetmek keyfi.
- **Ana menü penceresi (2026-12-14):** uygulama simgesi yerine canlı oda: kaldığın seviyenin odası kurulur, ev kamerası pencere boyunda küçük dokuya (640 px) çizer ve kendi kendine gezinir; rozet odanın kamera adını gösterir. **Kalktı (2026-12-21, V2):** canlı oda artık kurulmaz ve çizilmez; menüye dönünce bölüm odası ve paketleri bırakılır.
- **Ana menü orta alan V2 "Bayraklı yay" (kullanıcı kararı 2026-12-21, taslak `Tasarim/UI_Taslaklar/tur11/anamenu_orta2.html`):** logo ile OYNA arasında sarkık ipe asılı keçe flamalar, her dünyaya bir tane (Dünya 4 dahil, gri "Yakında"); açık dünya renkli, şimdiki dünya büyük ve hafifçe sallanır, biten dünyada hardal tik rozeti, kilitli dünya gri + kilit. Altta yarım daire "dikiş" yayı: şimdiki dünyanın ilerlemesi (ör. 32/40) sarı iplikle dikilir, ucunda iğne; altında dünya adı + yıldız şeridi, yeni açılan dünyada eğik "YENİ" rozeti. **Dokunma:** açık flama → Bölümler o dünyada açılır; kilitli flama silkelenir + tık sesi + titreşim + bildirim ("… bitince açılır · N/40" ya da "Yakında"). **Kutlama:** dünya bitince tik rozeti zıplar; yeni dünya açılınca kilit düşer, flama renklenip büyür, şerit ve yay yeni dünyaya geçer (bir kez; Bölümler kutlamasıyla çakışmaz, ana menü panoları gecikir). Kayıt: `ana.flamaAcilan`, `ana.flamaBiten`, `ana.yayGorulen`. Ölçüm (editör, 1080×1920): SetPass 42→31, çizim ~335→71, üçgen ~307 bin→1,3 bin, renderer 330→1. Kod `AnaMenuFlamalar`, `Flama`; kurulum `SahneKurucu.AnaFlama.cs`; doku `Araclar/Arayuz/anamenu_flama.py`.
- **Ses:** ana menü ve haritada müzik ("Curious Critters", Matthew Pablo, CC BY 3.0), bölüme girince yumuşakça bölüm müziğine geçer ("Deliciously Sour", Matthew Pablo, CC BY 3.0; rahatsız etmeyecek kadar kısık, menünün üçte biri); Ayarlar ve Mola'daki Müzik anahtarı ikisini birden açar/kapatır. Zıplamalarda (kedi, çocuk, hoplayan eşya) ağız harpı "boing"i. Çocuğun tepkileri gerçek çocuk sesi değil, çizgi film efektiyle (kullanıcı kararı 2026-12-14): istemediği eşyayı reddederken inen kaydırmalı ıslık, şaşırınca ("?" balonu) mantar tıpa "pop"u. Kazanınca konfetiyle parti düdüğü + ışıltı çınlaması.

- **İlke:** oyun mağazada yayınlanacakmış gibi ticari kalitede arayüzle geliştirilir; arayüz oyunun ilk izlenimidir (kullanıcı kararı).
- **Şablon: en çok kazanan mobil bulmacaların iskeleti + bizim 3B evimiz** (Royal Match / Homescapes yapısı; kullanıcı "sana bırakıyorum" dedi):
  - **Ana ekran = ailenin 3B evi.** Kamera bir odada; çocuk ortalıkta yaramazlık peşinde dolaşır. Menü ayrı bir liste değil, oyunun dünyası.
  - **Altta tek, kocaman "Bölüm X" düğmesi** (nabız atar). Bölüm haritası arka planda/ikincil.
  - **Üstte sayaçlar:** can (kalpler) ve yıldız. Ayarlar altta yuvarlak düğme.
  - **Meta ev (2026-12-16 · UI kararları 2026-12-17 tur 9; plan `Tasarim/Meta_Ev_Plani.md`, taslaklar `Tasarim/UI_Taslaklar/tur9/`):** ailenin evi oda oda (mutfak, salon, çocuk odası, bahçe…; ~20 seviyede 1 oda, oda başı ~12 eşya / ~50 yıldız). **Ana menü girişi (B):** OYNA'nın sağında aynı yükseklikte çamgöbeği keçe `Evim` kartı (`N/12` + alınabilir eşya rozeti), pencere sade kalır. **Genel görünüm (A):** bahçe adası panoraması (hafif zikzak odalar, ağaç/patika, cihaz saatine göre gündüz/akşam/gece, kilitli odada "Seviye N'de açılır", sağ üstte `+2★ ▶` 3 hak). **Düzenle ekranı (A):** iki ayrı mod; alt dikişli keçe çekmece (Mobilya/Süs/Duvar/Zemin, büyüyebilir), eşya seçilince çekmece gizlenir, yalnız sürüklerken hafif keçe ızgara çıkar, yarı saydam önizleme + üstten yüzen `✕ · ↻ · ✓ Al N★` hap barı; onay/iptalde çekmece geri gelir. Yıldız harcanır (ayrı bakiye; toplam kazanılan yıldız değişmez). Çocuk odada dolaşır, oda bitince kutlama + ipucu + kartpostal. **Performans:** ana menü yalnız görüntüler; ev/düzenle varlıkları yalnız Evim açılınca yüklenir. Kaza albümü ayrı kalır. Ayrıntılar planda (özet): eşya 2★ küçük süs / 4★ orta / 6–8★ büyük, önce çapa eşya (ocak/kanepe/yatak); yerleştirme zemin/duvar/eşya üstü, 90° döndürme, çakışmada kırmızı, envantere bedava geri alma; oda bitince +2 ipucu ve paylaşılabilir oda kartpostalı; Evim'de ödüllü reklam +2★ (günde 3); analitik `star_spend`, `item_buy`, `room_complete`. **Durum (2026-12-19, Entegrasyon Aşama 5): uygulandı** — 6 oda (Mutfak 1 · Salon 20 · Çocuk odası 40 · Koridor 60 · Banyo 80 · Yatak odası 100; Bahçe sonra), her odada A/B/C/D şekil (0/10/15/20★; mutfak adası, kahvaltı barı, koridor merdiveni ve kemeri, cam duşakabin, spa platformu Meta Ev şekillerinde), halılar ayrı zemin katmanı (mobilya üstüne konur), oda kartpostalı paylaşımı (`room_share`); mağaza yıldız paketi 2026-12-20'de eklendi (bkz. Mağaza ürünleri). **Yeni eşya ilk konuşta (2026-12-20):** dolap, raf, yatak, koltuk, kanepe gibi zemin eşyası en yakın boş duvara arkası dönük yaslanır (önü odaya); halı/paspas, masa, sandalye, tabure, puf ve küçük süsler odanın ortasına; duvar eşyası duvara; yer yoksa en yakın boş zemine. İç içe geçme kuralı aynı. Ayrıntı: `Tasarim/Entegrasyon_Is_Plani.md` Aşama 5.
  - **Duvar renk ve desenleri (kullanıcı kararı 2026-12-21; doku üreticisi `Araclar/Doku/duvar_desen.py`):** 12 duvar kâğıdı: Düz krem (0★), Düz adaçayı, Düz gül kurusu (3★), İnce çizgili, Puantiye, Pötikare (6★), Küçük çiçekli, Ekose, Zikzak, Dalga (8★), Yıldızlı (10★), Lambri + kâğıt (12★). Her desen kendi rengindedir; oyun ışığında grileşmesin diye dokular %13 açık üretilir (kart resmi asıl renkte). **Evim:** Düzenle çekmecesinde 6. sekme **Kâğıt** (Şekil sekmesi kalıbı): ilk kart "Odanın rengi", sonra desenler; karta dokununca duvarlar denenir, çekmece iner, altta `Vazgeç · Al N★` (alınmışsa `Seç`). Bir kez alınan desen her odada kullanılır (kayıt `ev.desenAl.<kimlik>`, seçili `ev.desen.<oda>`; analitik `star_spend` / `wallpaper_buy`). Ekran kapanırsa ya da geri basılırsa deneme geri alınır. **Bölümler:** 120 bölümün yaklaşık yarısında desen (`BolumVerisi.duvarDesen`, menü `Yaramaz/Entegrasyon/Duvar desenlerini kur`, oda şekilleri yeniden uygulanınca da çalışır; döküm `Loglar/DuvarDesen.txt`): Dünya 1'in ilk 5 bölümü ve dış mekânlar (bahçe, balkon, veranda, plaj) düz; desen oda tipinin havuzundan (ör. mutfak adaçayı/pötikare/puantiye/ekose, çocuk odası yıldızlı/puantiye/gül kurusu/çiçekli); aynı oda tipinde arka arkaya aynı desen yok; bulmacanın asıl nesnesi duvara takılıysa (saat, ayna, sigorta kutusu…) düz; okunurluk: duvara asılı her eşya desenin ortalama renginden Lab ΔE ≥ 10 uzak olmalı, yoksa o desen atlanır. **Teknik:** desen başına tek paylaşılan malzeme (`Yaramaz/DuvarDesen` gölgelendiricisi: URP Lit tabanlı, dünya uzayında döşer, yükseklik çizicinin tabanından ölçülür; lambri paneli her duvarda yerde başlar, Evim adası süzülürken desen kaymaz), Addressables `Duvar_Desen` grubu (adres `Duvar/<kimlik>`; bölüm yalnız kendi desenini, Evim yalnız açık odalarınkini yükler). Gece görüşü, kararma ve Saydamlaştırıcı (yarı saydam kopya) desenli duvarla çalışır; yan duvarlar %94 tonla gölgelenir.
  - **Geri çağırma bildirimleri (2026-12-16, yerel; Unity Mobile Notifications):** izin 3. seviyeden sonra kendi keçe kartımızla sorulur ("Hediyen hazır olunca haber verelim mi?"), "Evet" → sistem izni; reddederse 7 gün sonra bir kez daha, sonra hiç. Ayarlar'da "Bildirimler: Açık/Kapalı". Oyun arka plana geçince planlanır, açılınca silinir. Türler (öncelik sırası): seri bozulacak (bugün 19:00) > yarınki takvim hediyesi > sandık dolu > evde alınabilir eşya (+2 gün) > başlangıç paketi bitiyor (son 6 saat) > uzun süre gelmeyen (3., 7., 14., 30. gün). Günde en çok 1; 22:00–09:00 arasına düşen 10:00'a kayar; saat oyuncunun genelde oynadığı saatten öğrenilir. Bildirime basınca ilgili ekran açılır. 13 yaş altında (yaş kapısı) izin sorulmaz, bildirim planlanmaz, Ayarlar satırı gizlidir. Analitik: notif_permission, notif_open (notif_scheduled kaldırıldı: her arka plana geçişte şişiyordu).
  - **Bölüm geçişi kartpostalı (2026-12-16):** bir bölüm grubu bitip yenisine geçerken 3 karelik yazısız keçe kartpostal (bitirilen bölümün son odası, çocuğun yakın çekimi, yeni bölümün ilk odası); oyunun kendi odalarından çekilmiş görüntüler (`Resources/Kartpostal/b{grup}_{n}.png`, `SeviyeTest.KartCek` ile yeniden çekilir). Dokununca kart yana uçar, sıradaki düşer; her geçiş bir kez gösterilir.
  - **Bölüm içi sade, bölüm sonu coşkulu:** yıldızlar pıt pıt gelir; konfeti, sarsıntı, yaylanma.
- **Görsel dil — Keçe ve karton (kullanıcı kararı 2026-12-13, tur1 · C):** 3B oyuncak düğme denemesi beğenilmedi. Arayüz düz ve dokulu: dikişli keçe yamalar (keçe dokusu, kenardan içeride beyaz kesik dikiş, altta yumuşak gölge), puantiyeli krem duvar kâğıdı arka plan, yumuşak toprak renkleri (kiremit #c8604a, turuncu #d9704e, çamgöbeği #5f9488, mor #7d6aa8, hardal #e2a441, kahve #8a6a55, krem #fbf3e4). Simgeler düz beyaz.
- **Yerleşim (tur1 · C):** ana ekranda üstte kalpler rozeti + yıldız rozeti, keçe logo panosu, ortada 3B oda, altta kocaman "OYNA / Bölüm X", altında yuvarlak Bölümler ve Ayarlar. Bölüm içinde üstte durdur, bölüm rozeti, can rozeti; altında görev panosu; altta ipucu düğmesi (kalan sayısı rozetli). Bölüm sonu: kararma, krem keçe pano, "Harika!" şeridi, 3 yıldız, ödül rozeti, DEVAM, tekrar ve ev düğmeleri, keçe kırpıntısı konfeti.
- **Resmî Oyun Logosu & Mağaza Görselleri (kullanıcı kararı 2026-12-17):** Hem mağaza tanıtımlarında hem de **oyun içinde** (ana menü başlık logosu / açılış) şeffaf keçe-ahşap logo `Tasarim/Magaza/Logo_MischiefAtHome.png` kullanılır. Onaylı mağaza paketi (`Tasarim/Magaza/`): `AppIcon_1024.png` (yalnız mağaza taslağı; **uygulama ikonu değişmez, mevcut ikon kalır** — kullanıcı kararı 2026-12-18), `FeatureGraphic_Wide.png` (1024×500), `Logo_MischiefAtHome.png` (şeffaf), 5 dikey tanıtım görseli (`Promo_01..05.png`) ve `Magaza_Metinleri.md`.
- **Oda Şekilleri (A/B/C/D) & 3 Katmanlı "Yaşayan Ev" Simetri Sistemi (kullanıcı kararı 2026-12-17, bkz. `Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md`):** 1–40+ bölümlerdeki odalar ve Meta Ev, %0 kör nokta kuralıyla 4 standart kat planında (Tip A Klasik Kare, Tip B arka-sağ L-Tipi, Tip C 45° trapez Cumbalı, Tip D 45° Köşe Kesik; Meta Ev'de yıldızla açılır: 0★ / 10★ / 15★ / 20★) ve 3 katmanlı simetri/yaşayan ev yerleşimiyle kurulur (kör nokta doğuran bölme varsa `KAM 2` zorunludur).
- **3B Mobilya Yenileme, Primitif Yasağı & Doku/Malzeme Bütünlüğü Kuralı (kullanıcı kararı 2026-12-17, bkz. `Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md` §7):** **Oyunda artık hiçbir mobilya basit küp/primitif prefab olarak kullanılmayacaktır.** Tüm mobilyalar Blender'da üretilen ayrı parçalı, mobil optimize FBX modellerle kurulur: `Araclar/Blender/oda_yapilari/` (18 FBX) + `Araclar/Blender/mobilya_yenileme/` (13 FBX) ile oyundaki tüm eski primitif mobilya prefabları çıkarılıp yenileriyle değiştirilir. **Kaldırılabilir eşya kuralı:** Mobilya üzerindeki hiçbir hafif eşya (kırlent, yastık, kesme tahtası, kova, kürek, ütü, can simidi vb.) gövdeye bitişik/birleşik olmaz; parmakla kaldırılabilmesi ve altına anahtar/ipucu saklanabilmesi için ayrı alt nesne/prefab olarak ayrılır. Entegrasyonda oyundaki **tüm eşya ve mobilyaların** (Dünya 1–3 + Meta Ev + tüm yeni yapılar) doku, shader, pürüzlülük/parlaklık ve sıcak pastel-keçe renk paletinin birbirine tam uyumlu olması zorunludur. **Durum (2026-12-19):** 18 mobilya gerçek modele geçti ve kurulum hattına bağlı (`EntegrasyonMobilyalari`); FBX'i olmayan ~20 küp prefab `Tasarim/Entegrasyon_Is_Plani.md` Aşama 2'de "Blender'a işlenecekler" listesinde.
- **Yazı tipi:** Baloo 2 ExtraBold (başlık, düğme) + Baloo 2 SemiBold (gövde), OFL. Lilita One Türkçe harfleri (Ğ İ Ş ğ ş) içermediği için çıkarıldı.
- **Kamera — Ev kamerası (kullanıcı kararı 2026-12-13, maket görünümüne göre seçildi):** oyuncu, telefonundaki ev/bebek kamerası uygulamasından evi izleyen anne ya da baba. Kamera odanın tavan köşesine asılı, perspektif. Bölümde oyuncu boş yeri sürükleyerek kamerayı sağa-sola (±55°) ve aşağı-yukarı çevirir; parmak ekrandayken kamera parmağı neredeyse birebir izler (1 cm ≈ 9°; telefon testi 2026-12-13: eski 0,3 sn gecikme ve ekran genişliğine göre hassasiyet dikey telefonda zordu), kendi hareketleri (takip, kenar, kayma) motor gecikmesiyle (0,3 sn) yumuşar; telefon testi 3 (2026-12-14): parmakla çevirirken gecikme %25, eşya taşırken (kenar dönüşü, ikinci parmak) %50 azalır, dönerken hafifçe yatar, bırakınca kayıp durur, sınırda yaylanır. **Eşya taşırken kamera (2026-12-13):** (1) ikinci parmak boş yerde kaydırılır → kamera döner, eşya ilk parmağın altında kalır; (2) eşya ekranın kenar şeridine götürülür (yanlarda %20, üst/altta %13; 0,12 sn beklemeden sonra, kenara yaklaştıkça karesiyle hızlanır, en çok 50°/sn) → kamera o yöne döner, kenarda koyu kahve yön oku görünür. Eşya eldeyken çocuk takibi kamerayı döndürmez (bırakınca 2,5 sn daha bekler). Ana ekranda kamera güvenlik kamerası gibi kendi kendine gezinir. Kamera ile çocuk ya da tutulan eşya arasına giren mobilya yarı saydam olur. Filtre "Keçe gözetleyici" (5 taslak arasından seçildi, `Tasarim/UI_Taslaklar/kamera_filtresi/`): dikişli krem keçe köşe çerçevesi, kahve keçe rozette yanıp sönen ● KAYIT + saat, yeşil keçe rozette "SALON · KAM 1", sıcak sepya ton, yumuşak yatay tarama çizgisi, kahverengi kenar kararması, ince kumlanma, hafif balık gözü, geçişlerde kısa parazit; keçe arayüz filtreden etkilenmez. Şimdilik oda başına tek kamera; ileride KAM 1 / KAM 2 geçişli çok kameralı bölümler (altyapı hazır). Asıl sahne `Oyun_EvKamerasi.unity`; eski "maket" görünümü (dışarıdan, kesit oda) karşılaştırma için `Oyun.unity` sahnesinde duruyor.
- **Teknik:** UGUI (Canvas, 1080×1920 referans, genişliğe göre ölçek, güvenli alan). Keçe dokuları `Araclar/Arayuz/kece_doku.py` ile üretilir. Son işleme yok (düz renk; mobilde hafif).
- **Yayın panoları (2026-12-13):** Ayarlar (Ses aç/kapa, Kamera efektleri Tam/Az: tarama, parazit, balık gözü, kumlanma ve oda sarsıntısı kapanır; Emeği geçenler; Gizlilik politikası; İlerlemeyi sıfırla, ikinci dokunuşla onay; sürüm + Mekansuz Games). Bölüm içindeki durdur düğmesi artık **Mola** panosu açar (oyun zamanı durur: DEVAM, Baştan, Harita, Ses). Android geri tuşu: açık panoyu kapatır → bölümde mola → kaza/bitişte haritaya → haritadan ana ekrana → ana ekranda iki kez basınca çıkış. Uygulama arka plana gidince bölüm molaya girer. Eşya tepsisi (envanter yokken dokunuşları yutuyordu) kaldırıldı; can sistemi kapalıyken can rozetleri gizli. Görev ve bitiş yazıları iki satıra kayar. Geçiş düğmelerinde çift dokunma koruması. 60 fps, ekran kararmaz.
- **Taslaklar:** `Tasarim/UI_Taslaklar/` (tur1 düz — seçilen C, tur2 3B görünümlü, tur3_3b tarayıcıda gerçek 3B denemesi). Referanslar: Royal Match, Homescapes, Hitman GO, A Little to the Left, Monument Valley.

## 13. İlk açılış

0. **Stüdyo açılışı (2026-12-16, video kalktı, −2,8 MB):** Unity açılış ekranı kapalı; siyah zeminde MEKANSUZ GAMES logosu (`Resources/Acilis/Mekansuz_Logo.png`, 1024 px) yerinde sabit durur, üstündeki yumuşak kenarlı karanlık alttan yukarı kayarak kalkar (logo alttan yukarı açılır), hafif ışıltı sesi; ~2,2 sn, dokununca geçilir, ardından ana menü (`StudyoAcilisi.cs`). Menü tıklaması yumuşak keçe "pok" sesi (kendi üretimimiz); Ayarlar satırlarında yazı tam ortada ve hepsi aynı boyda.
1. Kısa tanıtım: ev, meşgul ebeveyn, yaramaz bakışlı çocuk (birkaç saniye, atlanabilir).
2. Hemen 1. bölüm. Sürükleme oynanarak öğretilir.
3. Yeni etkileşim ilk gerektiği bölümde öğretilir.

## 14. Referanslar

Kopyalanmaz, yalnız ilke alınır:
- **Brain Test, Tricky Story:** kısa, ters köşe, ipucu ve reklam ekonomisi.
- **DOP, Save the Doge:** tek dokunuşla anlaşılan problem, komik sonuç.
- **Unpacking:** ev eşyalarıyla sıcak, kelimesiz hikâye anlatımı.
- **Hidden Through Time:** izometrik oda, keşif, gizli etkileşim.

## 15. Açık konular

1. Aile ve çocuk isimleri, evin ve ailenin kimliği.
2. 10 bölümün kesin çözümleri ve sırası (deneme sırasında).
3. Can, reklam ve satın alma değerleri (son ürüne doğru).
4. Çıkış kapsamı: kaç ev/dünya, kaç bölüm (deneme sonucuna göre).
5. Mağaza uyumluluğu, gizlilik, yaş derecelendirmesi (karma kitle + yaş kapısı, 2026-12-16).
6. Dil tablosu biçimi: kendi basit tablomuz mu, Unity Localization paketi mi (paket onay ister).

## 16. Yol haritası (deneme sürümü)

| Adım | İş | Durum |
|---|---|---|
| 0 | Temiz proje, GDD, CLAUDE.md, Git | ✅ |
| 1 | Arayüz şablonu (taslaklar + referanslar) → Royal Match iskeleti + 3B ev; görsel dil: Keçe ve karton (tur1 · C) | ✅ |
| 2 | — | |
| 3 | Unity'de arayüz altyapısı: dikey ekran, güvenli alan, ortak keçe yama/düğme, yazı tipleri, geçişler, deneme akışı; ev kamerası (tavan köşesi, parmakla çevirme, saydamlaşma, Keçe gözetleyici filtresi) — kullanıcı onayladı 2026-12-13. Dil tablosu adım 4'e kaldı | ✅ |
| 4 | Ana menü, açılış, ayarlar — 2026-12-13: arkada 3B oda yerine puantiyeli krem duvar kâğıdı + iğneyle tutturulmuş iki pastel resim; menüdeyken dünya kamerası çizmez. Ayarlar bekliyor | ⏳ |
| 5 | Bölüm içi arayüz + bölüm verisi (ScriptableObject) + çocuk adım sistemi + dokunma/sürükleme — kuruldu (durum/geçiş ağı, yuvalar, kaza ekranı, kademeli ipucu, ortak prefablar, Bölüm 1 veriye taşındı), kullanıcı testi bekliyor | |
| 6 | ⏳ Bölüm 1–3, komik kaza ve bölüm tamam akışı (yıldız, konfeti) — kuruldu 2026-12-13 (donma, priz zinciri, oyuncak peşindeki kedi, kayıt), kullanıcı testi bekliyor | |
| 7 | Varlık seçimi: oda, eşya, aile modelleri, Mixamo animasyonları | |
| 8 | Bölüm 4–10, envanter ve birleştirme, zamanlı bölüm — 2026-12-13: 7 seviye eklendi (Koridor, Mutfak ×2, Banyo, Bahçe, Salon akvaryum, final); tasarımlar Tasarim/Seviyeler/, kullanıcı testi bekliyor | ⏳ |
| 9 | İpucu, bölüm haritası, yerel kayıt, can sistemi (kapalı) — 2026-12-13: dünya haritası kuruldu (aşağıya bak) | ⏳ |
| 10 | Ses, his, son cilalama, deneme | |
