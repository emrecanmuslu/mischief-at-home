# Evim (Meta Ev) — Kapsamlı Analiz ve Hata Raporu

**Tarih:** 26 Aralık 2026  
**Kapsam:** Evim bölümünün tüm kodları (`Ev.cs`, `EvOda.cs`, `EvDuzenle.cs`, `EvVarliklari.cs`, `OyunAkisi.Ev.cs`, `OyunAkisi.EvDuzen.cs`, `DuvarDesen.shader`, `EvIcerik.cs` ve bağlı oyun akışı/kayıt/arayüz dosyaları), 6 oda verisi, 76 eşya verisi, 62 model (prefab), 12 duvar kâğıdı, 76 katalog kartı görseli, Addressables paketleri ve 11 dil çevirisi.  
**Not:** Bu rapor yalnızca inceleme ve tespit amaçlıdır; **projede hiçbir kod, sahne, model veya veri dosyasına dokunulmamıştır.**

---

## Hızlı Özet

| Öncelik | Sayı | Öne Çıkanlar |
|---|---:|---|
| **Kritik** | 9 | Mobilyaların arkası dönük yerleşmesi, Yatak odasının 12/12 bitirilememesi (Yastık hiçbir yere konmuyor), eşyaların üstünde kalan sarı bulmaca halkaları, Büyük saksının Evim'de yok olması, Banyo rafının duvara 90° dik çıkması, Portmantonun yerde havada durması / duvardan taşması, şekil/kâğıt denerken eşyaya dokununca ekranın kilitlenmesi, Çocuk odası Cumba zemininin bozuk olması, ardışık seviyelerde yıldızın Evim'e yansımaması |
| **Orta** | 13 | Üstüne eşya koyma matematiği (8 mobilya üstüne hiçbir şey almıyor + havada yüzme), ince duvar eşyasında çarpışmanın bozulması, sürükleyince eşyanın masa içinden yere ışınlanması ve bırakınca 6 cm havada kalması, döndürünce üstündekilerin sessizce envantere düşmesi, hızlı kaldırmada yeni eşyanın silinmesi, 15+ eşyanın önizlemede saydam olmaması, alt oda kartlarının kaydırılamaması, uzun telefonlarda başlık/bildirim taşması, oda yapıları (merdiven korkuluğu duvar tarafında, kemer içinden eşya geçmesi), duvar kâğıdının kaydırırken hareket etmesi, oda bitiş ödül/kartpostal/bellek hataları, çocuğun kaza lekesiyle Evim'e gelmesi |
| **Küçük & Editör** | 7 | Editör kurucusunda yorum satırı tuzağı, kilitli oda seviye sayacının yanlış/eksik görünmesi, ilk oturum köprüsünde erken dokunma açıkları, halı/masanın üstündeki küçük eşyaya dokunmayı çalması, gece lamba parıltısının dönmesi, "YENİ!" bandının "TAMAM!"ı ezmesi, çift kişilik yatak için tek kişilik yatak kullanılması |

---

## 1. Kritik Hatalar

### 1.1. Çoğu mobilya odaya arkası dönük (ters) yerleşiyor ve katalog kartlarında sırtı görünüyor
* **Oyunda ne görürsün:** Odaya yerleştirdiğin fırın/ocak, buzdolabı, tezgâh, kanepe, koltuk, TV, kitaplık, komodin, drenajlı konsol, lavabo, klozet, çamaşır makinesi, gardırop ve şifonyer gibi ana mobilyaların **ön yüzü duvara yapışık**, düz/boş arka yüzü odaya bakacak şekilde geliyor. Aynı terslik katalogdaki kart resimlerine de yansımış; fırının, buzdolabının, TV'nin ve koltukların kartlarında sırtı/arkası görünüyor.
* **Neden oluyor:** Oyundaki eski mobilya modellerinin çoğu ön yüzü `-Z` yönüne bakacak şekilde üretilmiş; fakat oda yerleştirme kodu tüm zemin eşyalarına otomatik `+180°` çevirme uyguluyor, duvara yaslama hesabı ön yüzü `+Z` varsayıyor ve katalog fotoğraf çekicisi kamerayı `+Z` tarafından tutuyor. Buna karşılık yeni eklenen bazı dekorlar (`Dekor_KitaplikMini`, `Dekor_OyuncakSandigi`) `+Z` yönlü yapıldığı için odada iki farklı yön standardı birbiriyle çakışıyor.
* **Konum:** [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L327), [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L367), [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L433).

---

### 1.2. Yatak odası 12/12 bitirilemiyor (Kalıcı kilitlenme) + "Eşya üstüne eşya koyma" matematiği bozuk
* **Oyunda ne görürsün:**
  * **Yatak odası → Yastık (`yatakodasi.yastik`) hiçbir yere konamıyor.** Dolayısıyla satın alınamıyor ve Yatak odası **11/12'de kalıcı olarak tıkanıyor**, odanın bitiş ödülü (+2 ipucu) ve kartpostalı asla açılamıyor.
  * Ayrıca oyundaki **8 mobilya "üstüne eşya konur" işaretli olmasına rağmen üstüne tek bir küçük eşya (1×1 bile) kabul etmiyor:** Yatak odası **Şifonyer**, Çocuk odası **Mini kitaplık**, **Oyuncak sandığı** ve **Duvar rafı**, Koridor **Ayakkabılık**, Banyo **Lavabo** ve **Banyo rafı**.
  * **Salon** odasında ise üstüne eşya konabilen **tek mobilya** `Küçük dolap` (2×2 = 4 kare). Salon'da sadece üstüne konabilen 3 eşya var (`Kaktüs` 1×1, `Vazo` 1×1, `Çay takımı` 2×1 = toplam 4 kare, sıfır boşluk). Oyuncu önce `Küçük dolap`ı almadan bunlara dokunursa boş odada bile *"Odada yer yok: bir eşyayı kaldır ya da taşı"* gibi anlamsız bir uyarı alıyor. Ayrıca Salon'daki `Televizyon` (4×2) ve `Saksı` (3×2) eşyaları da "üstüne konabilir" işaretli ama odada onları taşıyabilecek büyüklükte bir masa/sehpa yok.
  * **Mutfak → Ocak** üstünde sadece orta şerit kabul ediliyor; `Ekmek kutusu` (2×2) ocağa konamıyor, `Tencere` (2×1) ise ocağın üstünde 90° döndürülemiyor.
* **Neden oluyor:**
  1. **Yatak** modelinde `ustuneKonur` kapalı (yani yastık yatağın üstüne konamıyor!). Yastık sadece `Ust` yüzey kabul ediyor ve boyutu `4×2` (100×50 cm). Yatak odasındaki `Komodin` (50×50 cm) zaten küçük, `Şifonyer` ise gerçekte 82×44 cm.
  2. Üstüne yerleştirme kontrolü (`EvOda.Uygun`), konacak eşyanın tüm ızgara karesinin (`0,25 m` katları) alttaki mobilyanın gerçek sınır kutusunun tamamen içinde kalmasını istiyor (yalnızca 2 cm esneklikle). Mobilyalar kendi ızgara hücrelerinin tam ortasına konduğu için, örneğin 2 hücre derinliğindeki (50 cm) bir şifonyer veya lavabo gerçekte 44 cm derinliğindeyse her iki kenardan 3 cm içeride kalıyor — bu da 2 cm toleransı geçtiği için o mobilyada **tek bir geçerli kare bile üretilmemesine** yol açıyor!
  3. **Havada yüzme sorunu:** Eşyaların üst yüksekliği için tanımlı `ustYukseklik` alanı çalışma zamanında hiç okunmuyor; yerine modelin **en tepe noktası** (`b.max.y`) alınıyor. Bu yüzden örneğin `Lavabo` üstüne bir şey konabilse musluk tepesinde (`96 cm`), `Mutfak rafı` / `Banyo rafı` / `Çocuk duvar rafı` üstünde ise yerleşik kavanoz, şampuan veya kitapların tepesinde **havada asılı** kalıyor.
* **Konum:** [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L355-L367), [EvEsyasi.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Veri/EvEsyasi.cs), [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L61-L162).

---

### 1.3. Bulmaca bölümlerinin sarı hedef halkaları ve kareleri Evim'deki eşyaların üstünde kalıyor
* **Oyunda ne görürsün:** Oyundaki bulmaca bölümlerinde "buraya eşya koy" anlamındaki parlak sarı halkalar ve sarı kare pedler Evim'deki mobilyaların üstünde durmaya devam ediyor (ve katalog kartı resimlerinde de görünüyor!):
  * **Mutfak → Ocak** (oyuncunun Evim'de satın aldığı **en ilk eşya!**): Fırının üstünde sarı halka yüzüyor.
  * **Mutfak → Duvar rafı:** Rafın üzerinde 2 adet düz sarı kare ped duruyor.
  * **Mutfak & Yatak odası → Duvar saati:** Saatin altında kocaman sarı halka sarkıyor.
  * **Koridor → Anahtarlık:** Anahtarlığın tam ortasına büyük sarı halka yapışmış.
  * **Yatak odası → Şifonyer:** Çekmecelerin önünde sarı halka var.
* **Neden oluyor:** Bölüm modellerini Evim için sadeleştirirken (`GorselKopya`) eşya pasif (kapalı) haldeyken `Yuva` bileşeni siliniyor. Normalde bu halkaları oyun başında gizleyen kod `Yuva.Awake()` içinde olduğu için hiç çalışmıyor; halkaların kendisi (`SpriteRenderer` veya `Kutu3B`) ise görsel parça sanılıp silinmeden bırakılıyor. Üstelik bu görünmez olması gereken halkalar eşyanın boyut hesabına da dahil olup hizalamayı kaydırıyor.
* **Konum:** [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L217-L227), [Yuva.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/Mekanik/Yuva.cs).

---

### 1.4. Koridor → "Büyük saksı" odaya konunca tamamen yok oluyor (sadece 2 minik toprak topağı kalıyor)
* **Oyunda ne görürsün:** Koridor'da 4★ verip aldığın `Büyük saksı`yı odaya yerleştirdiğinde saksıların tamamı kayboluyor; yerde sadece 2 küçük kahverengi toprak topağı görünüyor. (Ayrıca katalog kartındaki resminde bile bitkili bir ev saksısı değil, üst üste ters çevrilmiş 3 boş bahçe saksısı görünüyor.)
* **Neden oluyor:** `B4_BuyukSaksi.prefab` içindeki 3 saksı parçası çalışma zamanında kendi şeklini üreten `Canak3B` bileşeniyle yapılmış. Evim'in kopyalayıcısı (`GorselKopya`) sadece `Kutu3B`'yi koruyor, `Canak3B` bileşenini ise şeklini üretmeden siliyor.
* **Konum:** [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L219), [Canak3B.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/Mekanik/Canak3B.cs).

---

### 1.5. Banyo → "Banyo rafı" duvara 90° dik saplanıyor
* **Oyunda ne görürsün:** Banyo rafını duvara koyduğunda raf duvara paralel uzanmak yerine, bir tramplen gibi **duvardan 60 cm diklemesine odanın içine doğru saplanıyor.**
* **Neden oluyor:** `Mob_BanyoRafi.fbx` modeli yatay uzunluğu X değil Z ekseninde (`0,20 m × 0,34 m × 0,60 m`) modellenmiş. Bu yüzden boyutu `1×2` hesaplanıyor ve duvar yerleştirme kodu X eksenini duvara paralel, Z eksenini öne verdiğinde raf yan dönük kalıyor.
* **Konum:** `Assets/_Oyun/Prefablar/Mobilya/BanyoRafi.prefab`, [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L317-L329).

---

### 1.6. Koridor → "Portmanto" hem yerde ayaksız havada duruyor hem duvara çıkınca duvardan taşıyor
* **Oyunda ne görürsün:** `Portmanto` aslında duvara asılan, ayakları olmayan bir tahta ve üstünden sarkan mont/şemsiye modeli. Ancak hem zemin hem duvar eşyası (`Zemin | Duvar`) olarak tanımlandığı için:
  1. Satın alıp koyduğunda otomatik **zemine** konuyor; mont ve şemsiye yere sürtünürken üst tahta hiçbir desteği olmadan 1,66 m havada asılı kalıyor.
  2. Duvarın yanına sürükleyince bir anda duvara yapışıyor ama duvar yüksekliği sadece 1 kare (`25 cm`) tanımlı olduğu için 1,72 m'lik portmantoyu duvarın en tepesine kadar çıkarıp **odanın üstünden dışarı taşırabiliyorsun.**
* **Neden oluyor:** `EvIcerik` bir eşyada hem `Zemin` hem `Duvar` varsa boyutunu duvar yüksekliğine göre değil zemin izdüşümüne (`4×1`) göre hesaplıyor. `EvOda.IlkUygunYer` önce zemin deniyor, `EvDuzenle.Surukle` ise duvara yaklaşınca önce duvarı seçiyor.
* **Konum:** [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L121), [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L289), [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L276-L310).

---

### 1.7. Oda şekli veya duvar kâğıdı denerken odadaki bir eşyaya dokunmak ekranı kilitliyor
* **Oyunda ne görürsün:** **Şekil** veya **Kâğıt** sekmesinde ücretli bir seçeneğe basıp önizleme yaparken (altta "Al / Vazgeç" çubuğu açıkken) parmağınla odadaki mevcut bir eşyaya dokunursan, o eşya da aynı anda düzenleme moduna giriyor (ızgara ve yeşil/kırmızı taban açılıyor).
  * Onay düğmesi hâlâ şeklin veya kâğıdın fiyatını gösteriyor.
  * "Vazgeç"e bastığında duvar kâğıdı iptal oluyor, katalog rafı geri geliyor, alt eylem çubuğu kapanıyor **ama seçili eşya düzenleme modunda (ızgara ve renkli tabanla) ekranda takılı kalıyor.**
* **Neden oluyor:** `EvDuzenle.Update()` dokunma yakalarken o sırada bir şekil veya duvar kâğıdı önizlemesi olup olmadığını (`Deneniyor`) kontrol etmiyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L54-L79), [OyunAkisi.EvDuzen.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.EvDuzen.cs#L439-L515).

---

### 1.8. Çocuk odası → "Cumbalı" oda şeklinin zemin geometrisi bozuk
* **Oyunda ne görürsün:** Çocuk odasında `Cumbalı` şeklini seçtiğinde (veya önizlediğinde) cumbanın sol köşesinde zemin yüzeyi kendi üstüne katlanabiliyor, kenarda siyah/eksik üçgen yırtığı veya bozuk pah görünebiliyor.
* **Neden oluyor:** `Cumba(14, 14)` çevre noktalarını üretirken iki kez üst üste aynı noktayı `(7, 17)` ve `(7, 17)` ekliyor. Zemin kabartma (`MeshUretici.Kabart`) bu sıfır uzunluklu kenarda birbirine zıt normaller üretip iç köşeleri çapraz (papyon gibi) kesiştiriyor.
* **Konum:** [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L236), `Assets/_Oyun/Resources/Ev/CocukOdasi.asset`.

---

### 1.9. Ardışık seviye geçince kazanılan yıldızlar Evim'e hemen yansımıyor (3. seviye Evim köprüsü tetiklenmeyebilir)
* **Oyunda ne görürsün:** Oyuncu bölüm bitişinde ana menüye veya haritaya dönmeden doğrudan **Devam** diyerek üst üste bölümleri geçtiğinde, yeni kazandığı yıldızlar Evim'in harcanabilir yıldız sayacına (`Ev.Kazanilan`) işlenmiyor.
  * Özellikle **3. seviye bittiğinde** oyuncuyu Evim'e davet eden ilk oturum köprüsü (`EvKopruAc`) *"yeterli yıldızın var mı?"* kontrolünü güncel olmayan bu sayıdan yapıyor; oyuncu 1–2–3. seviyeleri arka arkaya 3 yıldızla bitirip 9★ toplasa bile Evim sayacı hâlâ eski değerde kaldığı için köprü açılmayabiliyor.
  * Aynı nedenle sistem bildirimleri de (`Ev.AlinabilirSayi`) yeni eşya alınabildiğini geç fark ediyor.
* **Neden oluyor:** Bölüm bitişinde `yildiz += yeni;` yapılıyor ama `Ev.Kazanilan = yildiz;` güncellenmiyor. `Ev.Kazanilan` yalnızca uygulama açılışında, harita/ana menü açıldığında veya bir yıldız sandığı toplandığında tazeleniyor.
* **Konum:** [OyunAkisi.Bitis.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Bitis.cs#L143), [OyunAkisi.IlkOturum.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.IlkOturum.cs#L131-L150), [OyunAkisi.YildizSayac.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.YildizSayac.cs#L49).

---

## 2. Orta Düzey Hatalar

### 2.1. İnce duvar eşyaları (`Flama`) diğer eşyaların içinden geçiyor + 45° eğik duvarlarda çarpışma kutusu bozuluyor
* **Oyunda ne görürsün:** Çocuk odasındaki `Flama` (`cocukodasi.bayrak`) duvardaki raf, tablo veya saatlerin tam üstüne/içine koyulabiliyor; kırmızı uyarı vermiyor. Ayrıca `Cumbalı`, `Köşesi kesik` ve `Sekizgen` odaların 45° çapraz duvarlarında eşyaların çarpışma kutusu küçülüp sıfırlanabiliyor.
* **Neden oluyor:** Çakışma denetimi her kutuyu `3 cm` daraltıyor (`Expand(-0.03f)`). Flama'nın kalınlığı yalnızca `1,2 cm` olduğu için kutunun kalınlığı **negatif** oluyor ve Unity'nin çarpışma kontrolü her zaman *"çakışma yok"* dönüyor. 45° duvarlarda ise kutu boyutu vektör olarak döndürülünce (`rot * size`) eksenlerden biri iptal olup `0` çıkabiliyor.
* **Konum:** [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L372), [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L417).

---

### 2.2. Masa üstündeki eşyayı kenardan 1 cm dışarı sürükleyince masanın içinden yere ışınlanıyor
* **Oyunda ne görürsün:** Bir masa, tezgâh veya dolap üstündeki eşyayı (ör. tencere, vazo, kaktüs) kenara doğru sürükleyip 1 kare dışarı taşırınca eşya masa hizasında kırmızı yanmak yerine bir anda **`y = 0` zemin seviyesine ışınlanıyor** ve masanın bacaklarının içinde kırmızı yanıp sönüyor.
* **Neden oluyor:** `Surukle` geçersiz üst nokta tespit edince `oda.Uygun(...)` `false` ve yükseklik `ch = 0` döndürüyor; sonraki satırda eşya bu `0` yüksekliğine taşınıyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L297-L298).

---

### 2.3. Eşyayı sürükleyip parmağını bırakınca 6 cm havada asılı kalıyor
* **Oyunda ne görürsün:** Bir eşyayı sürüklerken hafifçe yukarı kalkıyor (`+6 cm`), ama parmağını kaldırdığında yere geri inmiyor; sen **Koy**'a basana veya döndürene kadar havada asılı duruyor.
* **Neden oluyor:** Sürükleme sırasında `selT` `+0.06f` yukarı kaldırılıyor, fakat parmak bırakıldığında yalnızca esneme efekti (`PunchScale`) çalıyor, eşya yere indirilmiyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L75), [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L299).

---

### 2.4. Üstünde eşya olan mobilyayı döndürünce veya duvar rafını kaydırınca üstündekiler havada kalıyor / sessizce kayboluyor
* **Oyunda ne görürsün:**
  * Üstünde vazo/tencere olan bir masayı veya tezgâhı **döndürdüğünde**, üstündeki eşyalar masa ile birlikte dönmüyor; boşlukta havada kalıyor. Onayladığında ise oyuncuya hiçbir bilgi vermeden **sessizce envantere (kaldırılmışa) atılıyor.**
  * Masayı yeni bir yere taşıyıp taban yeşil yansa bile, üstündeki eşya yeni yerde başka bir şeye çarpıyorsa onay sonrası sessizce envantere düşüyor.
  * Üstünde eşya bulunan bir **duvar rafını** yukarı-aşağı sürüklediğinde, üstündeki eşyalar yukarı çıkmak yerine odanın derinliğine (Z eksenine) doğru havada uçuyor.
* **Neden oluyor:** `UstundekileriTasi()` taşıma farkını dönüş açısına göre çevirmiyor, duvar rafı için ise `(x, yükseklik)` koordinatını yanlışlıkla `(x, z)` zemin koordinatı gibi ekliyor. `Onayla()` ise mobilya döndüyse üstündekileri doğrudan `Ev.Kaldir()` ile sessizce kaldırıyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L161), [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L323-L331).

---

### 2.5. "Kaldır" deyip aynı eşyayı hemen tekrar seçince yeni konan eşya kendi kendine yok oluyor
* **Oyunda ne görürsün:** Bir eşyaya **Kaldır** (envantere al) dedikten hemen sonra (0,2 saniye içinde) katalogdan o eşyaya tekrar dokunursan, eşya odaya yerleşiyor ve saliseler sonra **kendi kendine ekrandan siliniyor**, arkada hata logu bırakıyor.
* **Neden oluyor:** `EnvantereAl()` oturumu hemen kapatıyor ama eski eşyayı 0,2 saniyelik küçülme animasyonu bittikten sonra `kimlik` adına göre (`oda.EsyaSil(kim)`) siliyor. Bu arada oyuncu aynı eşyayı yeniden oluşturursa, eski animasyon bitince **yeni oluşturulan eşyayı** siliyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L185).

---

### 2.6. Önizleme modunda 15'ten fazla mobilya yarı saydam olmuyor
* **Oyunda ne görürsün:** Henüz satın almadığın bir eşyayı odaya önizleme için getirdiğinde normalde yarı saydam (hayalet gibi) görünmesi gerekiyor. Ancak `Kanepe`, `Koltuk`, `Yatak`, `Masa`, `Sandalye`, `Lamba`, `Masa lambası`, `Kaktüs`, `Oval halı`, `Tablo`, `Küçük tablo` ve `Yastık` gibi eşyalar **%100 mat/dolu** görünüyor; bu yüzden oyuncu o eşyayı satın aldığını sanabiliyor.
* **Neden oluyor:** `Saydam()` fonksiyonu yalnızca prosedürel `plastik`, `ahsap` ve `duzRenk` malzemelerini saydamlaştırıyor; dokulu (KayKit, tablo, halı vb.) malzemeleri atlıyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L433-L444).

---

### 2.7. Hızlı döndürme / dokunmada eşya boyutu kalıcı bozuluyor + 90° döndürerek sığabilecek eşyaya "yer yok" deniyor
* **Oyunda ne görürsün:**
  * **Döndür (`↻`)** düğmesine art arda hızlıca basarsan eşya ya şişiyor ya da ezilip yamuk ölçekte kalıyor.
  * `Cumbalı` / `Sekizgen` odalarda büyük bir tabloyu döndürürken daracık 2 karelik duvar parçalarına geçip kırmızıya düşüyor.
  * Oda doluya yakınken dikey sığmayan ama yatay (90° dönük) rahatça sığabilecek bir eşyayı almaya çalışınca *"Odada yer yok"* uyarısı çıkabiliyor.
* **Neden oluyor:** `Tween.PunchScale` bir önceki animasyonu durdurup ölçeği `1`e sıfırlamadan üst üste çağrılıyor. `IlkUygunYer` ise zemin ve üst yüzey aramasında yalnızca `yon = 0` deniyor, 90° dönmüş halini (`yon = 1`) hiç denemiyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L126-L148), [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L437-L470).

---

### 2.8. Alttaki oda kartları kaydırılamıyor, dikey kaydırma odayı açıyor ve sürükleme bitince oda geri zıplıyor
* **Oyunda ne görürsün:**
  * Genel görünümde alttaki oda kartlarının kenarından bir sonraki/önceki kart ucundan görünüyor; oyuncu doğal olarak **kartın üstünden parmağıyla kaydırmaya çalışıyor ama hiçbir şey hareket etmiyor** (sadece yukarıdaki 3B odanın üstünden kaydırınca çalışıyor).
  * 3B odanın üstünde parmağını dikey (yukarı-aşağı) kaydırırsan, bunu "odaya dokunma" sayıp aniden Düzenle ekranını açıyor.
  * Odayı parmağınla sağa-sola kaydırıp bıraktığında 3B oda önce **1 kare geriye sıçrayıp** sonra yerine oturuyor.
  * Dükkân penceresi açıkken arkadaki kaydırma dinleyicisi devre dışı bırakılmamış.
* **Neden oluyor:** Alt raf (`evRaf`) dokunmaları yutuyor (`raycastTarget = true`) ve `EvKaydir` UI üstündeki dokunmaları reddediyor. Dokunma ayırt edicisi yalnızca yatay farka (`dx`) bakıyor, dikey farkı (`dy`) yoksayıyor. Bırakma anında `surukle` anında `0` yapıldığı için tabla hedef konumu bir anda zıplıyor.
* **Konum:** [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L265), [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L317-L331).

---

### 2.9. Uzun ekranlı modern telefonlarda (19.5:9 / 20:9 / 21:9) üst başlık yıldızlara biniyor ve bildirimler taşıyor
* **Oyunda ne görürsün:** iPhone 14/15/16, Galaxy S23/S24 gibi modern uzun ekranlı telefonlarda:
  * Üstteki oda başlığı (`"Çocuk odası"`, `"Yatak odası"` veya Almanca/Rusça uzun adlar) sağdaki **yıldız sayacının ve kırmızı `+` düğmesinin üstüne binebiliyor.**
  * Altta çıkan uyarı/bildirim hapları ekranın sol ve sağ kenarından **dışarı taşıyor**; yer ipucu hapında (`"Zemine / Duvara konur"`) simge ve yazı çerçevenin dışına çıkabiliyor.
  * 21:9 çok dar telefonlarda 3 düğmeli eylem çubuğunda (`Koy`, `Döndür`, `Kaldır`) düğme genişliği taşma yapabiliyor.
  * Klasik 16:9 telefonlarda çekmece büyütülünce (`CekmeceBuyuk`) 3B oda için çok dar (~180 px) bir şerit kalıyor; sağ/sol oklar çentikli ekranlarda merkeze göre biraz yukarıda duruyor.
* **Neden oluyor:** Sahnedeki ana menü arayüzü `matchWidthOrHeight = 0` (daima 1080 en) kullanırken Evim'in kurulduğu `Mekanik.Katman` `matchWidthOrHeight = 0.5f` kullanıyor. Uzun ekranlarda tuval genişliği `~918–978` birime daralıyor ama `EvBildir` (`1040f`), `evBaslik` (`540f`) ve `EylemYaz` (`300f` alt sınır) gibi değerler 1080 varsayımıyla yazılmış.
* **Konum:** [Mekanik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/Mekanik/Mekanik.cs#L41), [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L761-L825), [OyunAkisi.EvDuzen.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.EvDuzen.cs#L317-L420).

---

### 2.10. Oda yapılarında (Tip B / C / D) geometri ve çarpışma hataları
* **Oyunda ne görürsün:**
  * **Koridor → Merdiven sahanlıklı:** Merdivenin ahşap korkuluğu odanın açık kenarında değil, **sol duvarın içine gömülü** tarafta duruyor (açık taraf korkuluksuz kalıyor).
  * **Koridor → Ahşap kemerli:** Zemine koyduğun mobilyalar (konsol, ayakkabılık, puf vb.) **ahşap kemer sütunlarının tam içinden geçerek** yerleşebiliyor.
  * **Mutfak → Ada tezgâhlı:** İkinci bar taburesi ada tezgâhının sağ ucundan 1 kare dışarı sarkıyor (asimetrik duruyor).
  * **Banyo → Spa platformlu:** Platform odanın ~%23'ünü (30/132 kare) engelliyor ve platformun üstüne küvet/eşya koyulamıyor (oyuncu "spa platformuna küvet koyarım" diye düşünüp şaşırabiliyor).
* **Neden oluyor:** Merdiven kökü 180° döndürüldüğü için `-w/2` kenarı duvar tarafına düşüyor. Kemerin ızgara boyutu `(5, 0)` olduğu için zemin engel maskesine girmiyor ve `Uygun()` zemin eşyaları için `YapiKutulari` çarpışmasını kontrol etmiyor (yalnızca duvar eşyaları için ediyor).
* **Konum:** [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L151-L198), [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L336-L370), [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L257).

---

### 2.11. Duvar kâğıdı oda kaydırılırken duvarın üstünde kayıyor + alçak ön duvarlara da bulaşıyor + malzeme sızıntısı
* **Oyunda ne görürsün:**
  * Genel görünümde odalar arasında sağa-sola kaydırırken duvar kâğıdının deseni (kareli, çizgili, çiçekli, lambri vb.) odanın duvarına sabit kalmak yerine **duvarın üstünde yatay olarak yüzüp kayıyor** (sanki arkasında sabit bir perde varmış gibi).
  * Duvar kâğıdı odanın önündeki alçak kesit duvarlarının (`DuvarOn`, 30 cm) dışına ve üst kesitine de kaplanıyor; özellikle `Lambri` deseninde ön duvar kesiti garip durabiliyor.
  * Kâğıt sekmesinde ilk kez bir desene basıldığında anlık mikro takılma olabiliyor (önceden yüklenmiyor).
  * Evim'e girip çıktıkça klonlanan duvar kâğıdı malzemeleri bellekte birikiyor (bir sonraki bölüm açılana dek temizlenmiyor).
* **Neden oluyor:** `DuvarDesen.shader` dikey ekseni (`v`) nesne alt kenarına sabitlemiş ama yatay ekseni (`u`) doğrudan **dünya koordinatından (`w.xz`)** okuyor — oda yana kaydıkça `w.x` değiştiği için desen akıyor! Ayrıca `duvarKutulari` listesine ön alçak duvarlar da ekleniyor ve `EvKapatHemen` `Parca.OnbellekTemizle()` çağırmıyor.
* **Konum:** [DuvarDesen.shader](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Shaderlar/DuvarDesen.shader#L88), [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L105), [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L204).

---

### 2.12. Oda tamamlama ödülü, kartpostal fotoğrafı ve bellek yönetimi hataları
* **Oyunda ne görürsün:**
  * **Ödül kaybı:** Odanın son eşyasını koyduğun an kutlama başlar ama `+2 ipucu` ödülü ve kartpostal `0,9 saniye` sonra gelir. Eğer oyuncu o 0,9 saniye içinde Geri'ye basıp Evim'den çıkarsa oda *"ödülü verildi"* olarak kaydedildiği için **`+2 ipucu` ödülü kalıcı olarak yanar.**
  * **Yanlış oda fotoğrafı:** Aynı 0,9 saniye içinde başka bir odaya geçilirse, tamamlanan odanın kartpostalına **geçtiğin diğer odanın (hatta kilitli çatının!) fotoğrafı** basılır.
  * **Boş oda kutlaması:** Odadaki tüm eski eşyaları kaldırıp envantere alsan ve sadece son eşyayı satın alsan bile oda "tamamlandı" sayılır; **bomboş odanın fotoğrafıyla kutlama ve kartpostal** çıkar!
  * **Kartpostalda kayık arka plan:** Fotoğraf çekilirken kamera 4:3 oranına geçip yakınlaşıyor ama arkadaki puantiyeli keçe pano güncellenmediği için kartpostalın arka planı kayık veya kenarından boşluklu çıkabiliyor.
  * **Paylaşım mührü:** Daha önce bitmiş bir odanın kartpostalını sonradan tekrar açıp paylaştığında üstünde `"TAMAM!"` yerine yine `"YENİ ODA!"` yazıyor.
  * **Bellek sızıntısı:** Kartpostal açıkken Evim kapatılırsa `1024×768`'lik geçici fotoğraf dokusu (`RenderTexture`) ve Şekil sekmesinde üretilen oda planı dokuları (`evPlanDokulari`) serbest bırakılmıyor.
* **Konum:** [OyunAkisi.EvDuzen.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.EvDuzen.cs#L655-L749), [Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Cekirdek/Ev.cs#L102), [PaylasimKarti.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Arayuz/PaylasimKarti.cs#L76).

---

### 2.13. Evim'deki çocuk kaza lekesiyle/elindeki eşyayla görünebiliyor + son eşyada animasyon çakışması
* **Oyunda ne görürsün:** Bir bölümde yaramazlık kazası (un, çamur, köpük, ruj vb.) yaşadıktan sonra menüye dönüp hızlıca (0,6 sn içinde) Evim'e girersen — veya 3. seviye bitişinde Evim köprüsüyle doğrudan Evim açılırsa — Evim'in içindeki çocuk **üzerinde çamur/un/köpük lekeleriyle ya da elinde kırık parça/rujla** belirebiliyor. Ayrıca odanın son eşyası konduğunda çocuğun "bak ve zıpla" animasyonu ile "oda bitti zıpla" animasyonu aynı anda çalışıp birbirini kesebiliyor.
* **Neden oluyor:** `EvCocukKur` sahnedeki oyun içi çocuğun `Model` nesnesini doğrudan kopyalıyor; kaza izleri (`CocukIzi`) bu modelin içine ekleniyor ve menü temizliği `0,6 sn` gecikmeli çalıştığı için izler henüz silinmeden klonlanabiliyor.
* **Konum:** [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L870-L903), [CocukIzi.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/CocukIzi.cs#L68).

---

## 3. Küçük Hatalar ve Editör Riskleri

### 3.1. Editör kurucusunda gizli "saatli bomba" yorum hatası (`EvIcerik.cs`)
* **Ne olur:** Şu anki veriler daha önce üretildiği için hemen fark edilmiyor ama Unity menüsünden **`Yaramaz/Ev/İçeriği kur`** bir sonraki kez çalıştırıldığında, eşyaların Türkçe adı, fiyatı, yüzeyi ve kategorisi **hiç yazılmayacak** (tüm yeni/güncel eşyalar 2★, Zemin, Mobilya olarak sıfırlanacak).
* **Neden oluyor:** Satır 286'da bir satır içi `//` yorumu, aynı satırın devamındaki `e.adTr = t.tr; e.fiyat = t.f; e.yuzey = t.y; e.kategori = t.kat;` atamalarını yanlışlıkla yorum içine almış.
* **Konum:** [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L286).

---

### 3.2. Kilitli oda kartındaki seviye sayacı 1 eksik veya yanlış görünebiliyor
* **Oyunda ne görürsün:** Örneğin 20. seviyede açılacak `Salon` kartında oyuncu 19. seviyeye gelmişken çubuk `18/20` gösteriyor, `19/20`'yi hiç görmeden doğrudan açılıyor. Daha geride 0 yıldızla geçilmiş/atlanan bir seviye varsa sayaç o eski seviyeyi (ör. `4/20`) gösterebiliyor.
* **Neden oluyor:** Kart `Ev.AcikSeviye` yerine 0 tabanlı `OynanacakSeviye` değerini okuyor.
* **Konum:** [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L610).

---

### 3.3. İlk oturum (3. seviye sonu) Evim köprüsünde erken dokunma açıkları
* **Oyunda ne görürsün:** Köprü boyunca oyuncunun sadece `Ocak`'ı alması hedefleniyor; ancak büyük "Düzenle" düğmesi kilitliyken 3B odaya veya alt oda kartına dokunarak düzenlemeye girilebiliyor. `Ocak`'ı koyduktan sonraki `1,1 sn` bekleme süresinde oyuncu ikinci bir eşyaya dokunursa, süre dolunca zorla genel görünüme atılıyor.
* **Konum:** [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L329), [OyunAkisi.IlkOturum.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.IlkOturum.cs#L150-L185).

---

### 3.4. Halılar ve masalar, üstündeki küçük eşyalara dokunmayı zorlaştırıyor
* **Oyunda ne görürsün:** Masa veya tezgâh üstündeki küçük/alçak bir eşyaya (`Sabun`, `Ekmek`, `Çay takımı` gibi) ya da halının üstündeki küçük bir eşyaya dokunduğunda, bazen küçük eşya yerine alttaki masa veya halı seçiliyor.
* **Neden oluyor:** Dokunma algılama (`EsyaAltinda`) her eşyanın sınır kutusunu her yönden `+6 cm` büyütüyor. Bu da ince bir halıyı 8 cm kalınlaştırıyor, masanın sınırını üstündeki alçak eşyanın içine kadar yükseltiyor.
* **Konum:** [EvDuzenle.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvDuzenle.cs#L247).

---

### 3.5. Akşam/gece saatinde lambayı döndürünce ışık parıltısı kâğıt gibi incelip kayboluyor
* **Oyunda ne görürsün:** Akşam veya gece saatinde bir lambayı (`Lamba`, `Masa lambası`, `Gece lambası`) düzenlerken döndürdüğünde, etrafındaki sıcak parıltı yuvarlağı kameraya bakmaya devam etmek yerine lambayla birlikte dönüp yandan incecik bir çizgi gibi görünüyor (onaylayana dek).
* **Neden oluyor:** Parıltı düzlemi (`Parilti`) lambanın alt nesnesi olarak yaratılıyor ve sadece kurulum anında kameraya çevriliyor.
* **Konum:** [EvOda.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Dunya/EvOda.cs#L486-L497).

---

### 3.6. Yeni açılan odayı aynı oturumda bitirince kartta "TAMAM!" yerine "YENİ!" yazmaya devam ediyor
* **Oyunda ne görürsün:** Yeni açılmış bir odaya girip o anda tüm eşyalarını satın alırsan, alt karttaki köşe bandı `"TAMAM!"` olmak yerine `"YENİ!"` olarak kalıyor.
* **Neden oluyor:** `OdaKartiYaz` önce `evYeniNo == i` ("YENİ!") kontrolünü, sonra `Ev.TamamMi` ("TAMAM!") kontrolünü yapıyor.
* **Konum:** [OyunAkisi.Ev.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/OyunAkisi.Ev.cs#L619).

---

### 3.7. "Çift kişilik yatak" aslında tek kişilik çocuk yatağını kullanıyor (oysa çift kişilik model projede var!)
* **Oyunda ne görürsün:** Yatak odasının ana eşyası `Çift kişilik yatak` (`yatakodasi.yatak`), Çocuk odasındaki tek kişilik çocuk yatağıyla (`Yatak.prefab`, 1,12 m en) birebir aynı model.
* **Bulgu:** Proje içinde zaten `D2_CiftYatak.fbx` (`1,82 m × 0,98 m × 2,09 m`) hazır durumda mevcut ama henüz prefab/eşya olarak bağlanmamış.
* **Konum:** `Assets/_Oyun/Modeller/Esya/D2_CiftYatak.fbx`, [EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs#L151).

---

## 4. İyileştirme Önerileri ve Tartışma Soruları

Aşağıdaki başlıkları senin testte gördüklerinle karşılaştırıp soru-cevap şeklinde kararlaştırabiliriz:

1. **Mobilya yönü ve yerleştirme hissi:**
   * Tüm modellerin ön yüzünü tek bir standarda oturttuktan sonra, düzenleme modundaki yeşil/kırmızı taban plakasının ön kenarına **küçük bir yön oku** eklemek ister misin? Özellikle önü-arkası uzaktan zor seçilen (tezgâh, komodin, sehpa gibi) eşyalarda oyuncuya çok netlik sağlar.
2. **Eşya üstüne eşya koyma (`Ust`) kuralı:**
   * Şu an her mobilya için ızgara kenarı çok katı (`±2 cm`). Bunu **mobilya üst merkezine oturtma + gerçek masa/tabla yüksekliği (`ustYukseklik`) kullanma** şeklinde sadeleştirelim mi?
   * **Yatak odası:** `Yatak` üstüne `Yastık` konabilsin (ve yatak için hazır olan `D2_CiftYatak.fbx` kullanılsın) ister misin?
   * **Salon:** TV ve Saksı için sadece tek küçük komodin var; Salon'a bir **TV ünitesi / orta sehpa** eklemek veya TV/Saksı'yı zemine de konabilir yapmak daha mı mantıklı?
3. **Mutfak → "Zemin" (Halı/Kilim) sekmesi boş görünüyor:**
   * 6 odadan 5'inde halı/paspas var, yalnızca **Mutfak**'ta 0 adet (`"Bu odada bu türden eşya yok."`). Mutfak için bir **mutfak kilimi / yolluk** ekleyelim mi, yoksa boş kalan kategori sekmelerini o odada gizleyelim mi?
4. **"Oda Tamamlandı" kuralı:**
   * Şu an bir odadaki tüm eşyaları **satın almak** (envanterde dursalar bile!) odayı tamamlayıp kartpostal çekiyor. Sence tüm eşyaların **odada yerleştirilmiş olması** şartı mı aransın, yoksa satın almak yeterli mi (en azından boş oda fotoğrafı çekmemesi için)?
5. **Alt oda kartı karuseli etkileşimi:**
   * Hem üstteki 3B odadan **hem de alttaki oda kartlarından** sağa-sola kaydırarak oda değiştirebilmek çok daha doğal hissettirir. Bunu ekleyelim mi?
6. **Yıldız ekonomisi dengesi:**
   * Mevcut toplam içerik: **76 eşya (301★) + 18 ücretli oda şekli (270★) + 12 duvar kâğıdı (78★) = 649★.**
   * 120 bölüm × 3★ = **360★** (kalan ~289★ günlük görevler, yıldız sandıkları ve ödüllü reklamlardan geliyor).
   * Sadece tüm eşyaları almak (301★) 120 bölümle rahatça ulaşılabilir ve güzel dengelenmiş; ancak oda şekilleri (oda başı 45★) şu an eşyalardan neredeyse daha pahalı. Şekil ve kâğıt fiyatlarını mevcut haliyle mi tutmak istersin, yoksa biraz aşağı çekmeyi düşünür müsün?
7. **Evim'de yaşam / canlılık dokunuşu:**
   * Şu an çocuk odada sabit bir köşede durup eşya konunca ona bakıp zıplıyor. İlerisi için çocuğun yerleştirilmiş koltuk/yatak/halı gibi boş alanlara ara sıra kısa yürüyüşler yapması veya akşam saatlerinde lamba açılıp kapanınca tepki vermesi gibi küçük canlılıklar ister misin, yoksa sade/hafif kalması mı tercih?

---

*Hazır olduğunda senin testte bulduğun hatalarla bunları karşılaştıralım; eksik kalan veya senin yakaladığın başka bir şey varsa onları da ekleyip tek tek hangilerini nasıl çözeceğimize karar verelim.*

---

## Uygulama durumu (2026-12-26)

Her bulgu önce kodda doğrulandı, sonra kök nedeninden düzeltildi. Commitler: `76bfb310` (çekirdek kod), `40c6ed64` (eşya/oda verisi + kart resimleri), `322a46d3` (akış + üst çubuk hizalaması), son commit (GDD + bu bölüm). Kayıt göçü: oda kurulurken her kayıtlı eşya yeniden denetlenir; geçersiz kalan aynı yüzeyde en yakın uygun yere taşınır, yer yoksa envantere bedava döner ve "N eşya envantere alındı" notu çıkar (sessiz kayıp yok). Oyuncu kaydının biçimi değişmedi.

### 1. Kritik
| # | Durum | Ne yapıldı | Commit |
|---|---|---|---|
| 1.1 | Düzeltildi | Yön standardı: model ön yüzü −Z, zeminde `yon×90°` (eskisi 180+yon×90). Ön yüzü +Z olan 3 model (baharatlık, mini kitaplık, oyuncak sandığı) kayıtta 180°. Katalog resimleri önden-yandan yeniden çekildi. Kayıtta yön değeri aynı kalır (iz 180° simetrik). | 76bfb310, 40c6ed64 |
| 1.2 | Düzeltildi | Üst yüzey modelden ölçülür (`EvEsyasi.ustAlan` + `ustYukseklik`, `EvIcerik.UstYuzey`: aşağı ışın, en kalabalık yatay katman, en büyük dikdörtgen). Konum alan içinde denetlenir (±3 cm). Yatak odası yatağı `D2_CiftYatak` (üstüne konur, yastık yeri var); oda 12/12 bitirildi (Play'de denendi). | 76bfb310, 40c6ed64 |
| 1.3 | Düzeltildi | `Yuva.IsaretleriGizle`: Evim kopyasında ve katalog resminde bölüm halkaları gizli. | 76bfb310 |
| 1.4 | Düzeltildi | Görsel kopyada `Canak3B`/`Sekil3B` korunuyor; ayrıca `B4_BuyukSaksi` bir bölümün dağınık bahçe saksısıydı (yerde toprak topakları): Büyük saksı artık `Dekor_SaksiMonstera` ×1,5. | 76bfb310, 40c6ed64 |
| 1.5 | Düzeltildi | Banyo rafı `donusY −90` (duvara sırtı yaslı). | 40c6ed64 |
| 1.6 | Düzeltildi | Portmanto duvar eşyası (yüzey Duvar, kategori Duvar); duvar sınır denetimi eklendi. | 76bfb310, 40c6ed64 |
| 1.7 | Düzeltildi | `EvDuzenle.Engel`: deneme, kartpostal, kutu, dükkân, köprü ve dokunma kilidi sırasında düzenleme dokunuşu alınmaz; sürükleniyorsa bırakılır. | 76bfb310, 322a46d3 |
| 1.8 | Düzeltildi | `EvOdasi.Ayikla` ardışık/ilk-son aynı noktaları atar (çalışma anında ve veride); cumba konturu yeniden yazıldı. | 76bfb310, 40c6ed64 |
| 1.9 | Düzeltildi | Bölüm sonu ve ilk oturum köprüsü `Ev.Kazanilan`'ı hemen günceller. | 76bfb310 |

### 2. Orta
| # | Durum | Ne yapıldı | Commit |
|---|---|---|---|
| 2.1 | Düzeltildi | Döndürülmüş kutu boyu mutlak matrisle (`DonmusBoy`), çakışmada 3 cm daraltma (`Daralt`); ince duvar eşyası da sayılır. | 76bfb310 |
| 2.2 | Düzeltildi | Sürüklerken üst yüzey ev sahibinin düzleminde ve ölçülen alanında aranır; geçersizde yükseklik korunur (yere ışınlanma yok). | 76bfb310 |
| 2.3 | Düzeltildi | Bırakınca eşya yüzeyine iner. | 76bfb310 |
| 2.4 | Düzeltildi | Üstteki eşyalar ev sahibinin yerel ekseninde tutulur; döndürme/taşımada birlikte gider, sığmazsa en yakın yere, yoksa envantere + bildirim. | 76bfb310, 322a46d3 |
| 2.5 | Düzeltildi | Envantere alınan nesne sözlükten hemen çıkar, tween sonunda yalnız o nesne silinir. | 76bfb310 |
| 2.6 | Düzeltildi | Saydam önizleme ortak `Saydamlastirici.SaydamEsi` ile, tüm malzemeler için. | 76bfb310 |
| 2.7 | Düzeltildi | Punch yığılması yok (StopAll + ölçek 1); döndürmede sığmazsa en yakın uygun yer aranır. | 76bfb310 |
| 2.8 | Düzeltildi (yeniden) | İlk düzeltme cihazda yetmedi (kullanıcı telefonda gördü: kaydırma çalışmıyor, kartlar ekrandan taşıyor). Kök neden: şerit `Pointer.current` ile elle okunuyordu ve kartlar raf genişliğinde serbest duruyordu; telefonda dokunuş EventSystem'e (kart düğmesi) gidiyor, el okuması onunla yarışıyordu. Yeni: `SeritKaydir` (ScrollRect alt sınıfı, EventSystem'in gerçek dokunma akışı). Şerit ekran içinde (iki yanda `ArayuzOlcu.Kenar`, simetrik, RectMask2D), **sayfa sayfa**: bir kaydırma = tek kart (hızlı/uzun kaydırmada da), gelen kart ortaya yumuşakça oturur ve o oda seçilir (3B oda da geçer); uçlarda lastik gibi esner, geri döner; kısa dokunuş kartı seçip ortalar; sürükleme tıklama sayılmaz. 3B oda kaydırması ile şerit aynı seçimi paylaşır. Kart dizilimi görünüm enine göre (tuval ölçeği oturmadan kurulsa da). Evim açıkken sürükleme eşiği yoğunluğa göre ~2 mm. | bu tur |
| 2.9 | Düzeltildi | Üst çubuk ortak `ArayuzOlcu` + `GenislikOlcegi` (bkz. İş 2); bildirim, not ve eylem hapları tuval genişliğine bağlı. 1290×2796, 1080×1920, 1170×2532, 1536×2048, de/ru'da taşma yok. | 322a46d3 |
| 2.10 | Düzeltildi | Merdiven korkuluğu açık tarafta, kemer sütunları zemin eşyasını engeller, ada taburesi simetrik. **Spa platformu (karar 4):** platform yükseltilmiş zemin sayılır (`EvOda.Yukseltide/ZeminY`, döşeme 0,18 m, öndeki basamak satırı hariç); zemin eşyası izi tamamen platformdaysa döşemeye oturur, yarısı platformda yarısı yerde olmaz. Küvet platforma döndürülerek konur (6×4 iz, y 0,18; SS36). | 76bfb310, 40c6ed64, bu tur |
| 2.11 | Düzeltildi | `DuvarDesen` Evim'de nesneye bağlı (`_DesenNesne` global, bölümlerde 0 → bölüm görünümü değişmez); ön alçak duvar desensiz; çıkışta Parca/Saydamlaştırıcı önbelleği + `UnloadUnusedAssets`; desenler raf açılınca önden yüklenir. | 76bfb310, 322a46d3 |
| 2.12 | Düzeltildi | Ödül kutlamayla birlikte verilir (Evim kapanırsa ipucu sessiz eklenir), fotoğraf tamamlanan odadan, gizli tabla geçici açılır, gök panosu fotoğraf oranına uyar, mühür ilk paylaşımdan sonra "TAMAM!", çıkışta fotoğraf ve plan dokuları bırakılır. **Boş oda kutlaması (karar 1):** oda artık bütün eşyaları odaya **yerleştirilince** biter (`Ev.Tamam` = konulan sayısı); envanterdeki sayılmaz. Kutlama/kartpostal/+2 ipucu yalnız o zaman, bir kez (`ev.bitti.<oda>` hiç silinmez). Eşya kaldırılınca oda "bitmemiş"e döner, kart ve rozet konulan sayıyı gösterir, "Odayı bitirmek için bütün eşyaları odaya yerleştir" notu çıkar; ödül tekrar verilmez. | 322a46d3, bu tur |
| 2.13 | Düzeltildi | Evim çocuğunda kaza izi temizlenir; son eşyada zıplama StopAll sonrası. | 322a46d3 |

### 3. Küçük
| # | Durum | Ne yapıldı | Commit |
|---|---|---|---|
| 3.1 | Düzeltildi | Yorum içine kaçmış atamalar ayrı satırda; mevcut veri tabloyla aynı (doğrulandı). | 76bfb310 |
| 3.2 | Düzeltildi | Kilitli kart sayacı `Ev.AcikSeviye` ile. | 322a46d3 |
| 3.3 | Düzeltildi | Köprüde 3B oda ve kart dokunuşu yalnız büyük düğmeyi dürter; Ocak sonrası bekleme boyunca düzenleme engelli. | 322a46d3 |
| 3.4 | Düzeltildi | Dokunma önce gerçek kutuya, sonra genişletilmiş kutularda en küçük eşyaya; üstteki küçük eşya öncelikli. | 76bfb310 |
| 3.5 | Düzeltildi | Parıltı alt nesnesi döndürmeden sonra yeniden kameraya çevrilir. | 76bfb310 |
| 3.6 | Düzeltildi | "YENİ" bandı tamamlanan odada gösterilmez. | 322a46d3 |
| 3.7 | Düzeltildi | Yatak `Mobilya/D2_CiftYatak` (1.2 ile birlikte). | 40c6ed64 |

### 4. Öneriler ve sorular — kullanıcı kararları (2026-12-26) ve uygulama
| Karar | Ne yapıldı |
|---|---|
| 1. Oda tamamlama: yerleştirmek şart | `Ev.Tamam/KonulanSayi/OzetTamam`; ana menü kartı, Evim kartı, üst rozet ve "TAMAM!" bandı konulan sayıyla. Eski "hepsi alındı" anahtarı (`ev.tamam.`) artık yazılmaz, silinmez (özet yoksa yedek). Eski kayıtta ödülü verilmiş oda: ödül geri alınmaz, tekrar verilmez. Doğrulama: Mutfak 13 konulu + kilim envanterde → 13/14, kutlama yok (SS22); kilim konunca kutu + ipucu 20→22 (SS24); ocak kaldır/koy → ödül tekrar yok, ipucu 22 kaldı; buzdolabı kaldırınca not (SS25). |
| 2. Mutfak kilimi | `mutfak.kilim` "Mutfak kilimi", koridor kilimi modeli (`Esya/KucukHali`), 4★ (öbür odalardaki halılarla aynı band), Zemin sekmesi; kart resmi üretildi; ad 11 dilde. Mutfak 13 → 14 eşya. |
| 3. Salon TV ünitesi | Projedeki `Mobilya/Televizyon` prefabı ikiye ayrıldı: `Prefablar/Ev/Dekor_TvUnitesi` (konsol, `Yapi_TVUnitesi.fbx`) ve `Dekor_Televizyon`. `salon.tvunitesi` 4★, ölçek 1,1, üstü ölçüldü (1,02×0,46 m, y 0,495); TV ve saksı üstüne konur (SS26, SS35; ikisi yan yana sığmaz, biri). Salon 13 → 14 eşya. |
| 4. Spa platformu | Bkz. 2.10. Üst yüzey payı ±3 → ±4,5 cm (saksı ünitenin tam kenarına oturabilsin). |
| 5. Yön oku | Düzenlemede seçili eşyanın taban plakasının ön kenarında küçük ok (iki çubuk, plakayla aynı yeşil/kırmızı); yalnız eşya seçiliyken, duvar eşyasında yok. Yassı eşya (halı) seçiliyken 2,4 cm kalkar, plaka onu örtmez (SS23, SS26, SS35, SS36). |
| 6. Yıldız fiyatları | Dokunulmadı. |
| 7. Evim çocuğu canlılık | 8–15 sn'de bir boş zemine / konmuş koltuk-kanepe önüne / halı ortasına 0,6–2,4 m yürür, 1,5–3 sn durur, döner. Yol 8 cm'de bir hücre hücre denetlenir (beden yarıçapı 20 cm, eşyaların içinden geçmez; halının üstünden yürür). Mevcut `Yuruyus` katmanı (Yuru, `Faz`); Update yok (eşyordam + tween). Düzenleme oturumu, kutu, kartpostal, kutlama ya da bak-zıpla tepkisi varken yürümez, başlamışsa kesilir. Akşam/gece lamba konunca/kalkınca kısa tepki (sevinç / odaya bakıp şaşırma). Doğrulama: Banyo'da 34 sn'de 2 gidiş-dönüş (SS37). Not: yürüyüş katmanı sorgusu önce etkin olmayan Animator'a yapılıyordu (uyarı + yürümeme); etkinleşince sorulacak biçimde düzeltildi. |
| 8. Seviye 116 ipucu | Kök neden: 116'da iki hedef tepe var; tepe2 (pusula) gizli son, tepe3 (robot) asıl yol. Test çözücüsü `Dedektor.TestCoz` listede ilk tepeyi (tepe2) kazdığı için asıl adım yapılmış sayılmıyordu. Oyun mekaniği değil test çözücüsü hatası: çözücü artık durumun gizli olmayan geçişine bağlı noktayı seçer (`BolumYoneticisi.AsilGecis`). |
| Ek A. Oda kartı şeridi | Bkz. 2.8. 4 çözünürlükte, de/ru'da görüntüyle denendi (SS27, SS29, SS31, SS33); dokunmatik benzetimle (Input System Touchscreen olayları): 270 px sürükleme → tek kart; 600 px hızlı kaydırma → yine tek kart; komşu karta kısa dokunuş → seçilip ortalandı; ilk kartta sağa çekme ~74 birim esneyip geri döndü. |
| Ek B. Katalog sekmeleri | Sekmeler küçültülmeden (166×190, dokunma ≥120) ekran içinde: sığarsa eşit aralıklı, sığmazsa yatay parmak şeridi (ataletli, uçlarda esner, son görünen sekme yarım görünür, kenarlar yumuşak solar); seçili sekme görünür alana kayar; sürükleme sekme değiştirmez. 1290×2796 ve 1170×2532'de (dar tuval) kaydırılabilir şerit, 1080×1920 ve 1536×2048'de altısı sığar (SS28, SS30, SS32, SS34). |

### İş 2 — Evim üst çubuk hizalaması
Ortak ölçü kaynağı `Assets/_Oyun/Kod/Arayuz/ArayuzOlcu.cs` (geri 120, başlık 520×112, sayaç 210×100, turuncu "+" 48, ilerleme rozeti 230×90, kenar 36, orta çizgi 90, en küçük dokunma 120). Harita, ana menü, albüm rozeti ve yıldız "+" rozeti sahne kurucuda bu sabitlere bağlandı (değerler aynı, sahne yeniden kurulmadı). Evim tuvali match 0.5 olduğundan üst çubuk `GenislikOlcegi` ile 1080 birimine ölçeklenir (yalnız boyut değişince, Update yok). Önce/sonra: `Captures/2026-12-26_Evim/` (SS02–SS06 önce, SS08–SS15 sonra).

### Kararlar turu — regresyon ve doğrulama (2026-12-26, akşam)
- Önce hedefli: `SeviyeTest.Regresyon(116, 1, 3, 8, 44, 95, 110, 120)` → 8/8 GEÇTİ, ipucuHata=0 (116 artık 0). Dedektör test çözücüsü değiştiği ve 40'tan fazla bölüm dedektörü andığı için ardından **tam `Regresyon(1, 120)`: 120/120 GEÇTİ, hata=0, toplam ipucuHata=0** (`MischiefAtHome_Derleme/Kontrol/regresyon.txt`).
- Seviye denetimi: 120 seviye, 0 hata. Ana sahnede kayıp betik ve eksik referans yok. Derleme 0 hata, yeni uyarı yok (Evim çocuğunun "Animator is not playing" uyarısı bu turda bulunup giderildi).
- Evim baştan sona (1080×1920, tr): Mutfak yerleştirmeden bitmeme + kilimle bitme + ödül bir kez (SS22–SS25), Salon TV ünitesi üstünde TV + yön oku (SS26), ünitenin üstünde saksı (SS35), Banyo spa platformunda küvet (y 0,18, SS36), çocuk yürüyüşü (SS37). Oda şeridi ve sekmeler 4 çözünürlük + de/ru (SS27–SS34). Görüntüler `Captures/2026-12-26_Evim/`.
- Testten sonra oyuncu kaydı yedekten geri yüklendi, dil tr.
- Commitler: `b71b8037` (kod), `292539fb` (veri/prefab/resim/Addressables/11 dil), son commit (GDD + bu bölüm).

### Regresyon ve doğrulama (2026-12-26)
- `SeviyeTest.Regresyon(1, 120)`: **120/120 bölüm GEÇTİ**, hata=0, toplam **ipucuHata=1** (Seviye 116 `D3_116_KaranlikKum`, `[kaz] dedektor` adımı "yapıldı ama tamam sayılmıyor"). Bu turdan değil: aynı gün önceki koşuda (`regresyon_86_120.txt`, değişikliklerden önce) da aynı adım iki kez çözülüyordu; dedektör/kum mekaniğine dokunulmadı. Açık kalan madde olarak not edildi.
- Ortak koda dokunulan yerler (DuvarDesen.shader, Saydamlaştırıcı) Seviye 8, 44 ve 95'te görsel olarak denetlendi: bölümlerde `_DesenNesne = 0`, desen eskisi gibi.
- Seviye denetimi: 120 seviye, 0 hata. Ana sahnede eksik referans ve kayıp betik yok.
- Evim uçtan uca: Mutfak'ın 13 eşyası alındı ve yerleştirildi (5'i tezgâh üstüne), masa ve tezgâh döndürüldü (üstündekiler birlikte döndü, yükseklik 0,90), papatya envantere alınıp yeniden kondu, oda bitti, hediye kutusu ve kartpostal doğru oda fotoğrafıyla açıldı. Yatak odasında yastık yatağın üstüne kondu (h 0,55), oda 12/12 bitti. Testten sonra oyuncu kaydı yedekten geri yüklendi.
