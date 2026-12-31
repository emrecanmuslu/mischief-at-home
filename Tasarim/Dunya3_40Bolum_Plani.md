# Mischief at Home — Dünya 3 (Seviye 81–120) Uygulamaya Hazır Master Tasarım ve Teknik Şartname

> **Tema:** **"Büyükanne Yazlığı ve Avlu"** — 5 Bölüm × 8 Seviye = **40 Seviye** (Seviye 81–120).  
> **Hedef Okur:** Bu belge, Dünya 2 tamamlandıktan sonra (veya paralel olarak) başka bir yapay zekânın / geliştiricinin tahmin yürütmeden **Paket 6–10 (8'er seviye)** hâlinde doğrudan üretim, içe aktarma, 11 dil yerelleştirme ve otomatik test yapabilmesi için eksiksiz teknik başvuru kaynağıdır.  
> **Bağlı Kurallar:** [CLAUDE.md](../CLAUDE.md), [GDD.md](../GDD.md), [Mekanik_Havuzu.md](../Mekanik_Havuzu.md), [Yaramazlik_Kutuphanesi.md](Yaramazlik_Kutuphanesi.md), [Meta_Ev_Plani.md](Meta_Ev_Plani.md) ve [Dunya2_40Bolum_Plani.md](Dunya2_40Bolum_Plani.md) §0 ortak altyapısı (Dünya 2'de eklenen `IBaslangicDurumu`, `dil_cikar.py` JSON taraması ve dinamik `SeviyeTest` burada da aynen kullanılır).

---

## 0. Uygulayıcı Yapay Zekâ İçin Dünya 3 Ön-Gereksinimleri

1. **Tek Oyun Sahnesi (`Oyun_EvKamerasi.unity`):** Yeni `.unity` sahnesi kurulmaz. Yeni mekânlar (`Veranda.prefab`, `PlajAvlu.prefab`) mevcut `Bahce.prefab` mimarisi geliştirilerek `Assets/_Oyun/Prefablar/Oda/` altında özgün prefab olarak kurulur; diğer 5 yazlık iç oda mevcut prefabların geliştirilmiş yazlık teması + özgün mobilya/dekor yerleşimidir.
2. **Mevcut Karakter ve Fizik Uyumu:** Karpuz pijamalı `Cocuk.prefab` ve `Kedi.prefab` yazlık atmosferine birebir uyar. Büyükanne, tıpkı `YnUyuyanBaba` gibi sallanan koltukta uyuyan keçe/low-poly model (`D3_UyuyanBuyukanne`) veya kapıdan giren `AnneGelisi` varyasyonu olarak kurulur (ağır yeni Humanoid rig zorunlu değildir).
3. **`BolumYoneticisi.KaliciDurum` Ekleri:** Dünya 2 listesine ek olarak Dünya 3 kalıcı durumları yer almalıdır:
   ```csharp
   || s == "yuzdu" || s == "bulundu" || s == "dengelendi" || s == "labirentBitti"
   || s == "yansidi" || s == "golgeAcik" || s == "frekansTuttu"
   ```
4. **Telefon Denge Sensörü Altın Kuralı (`Mekanik_Havuzu.md` §2 — KESİN UYULUR):**
   - `DengePopUp` (Kule/Tepsi Dengesi ve 2B Labirent Kutu) **asla mutlak telefon dikliği (`x = 0`) baz almaz**.
   - **Göreli Kalibrasyon:** Pop-up açıldığı andaki `Accelerometer.current.acceleration` vektörü `sıfır referans açısı` kaydedilir; oyuncu o tutuş açısından itibaren `±18°` eğerek kontrol eder (yatakta yan uzanan oyuncular sorunsuz oynar).
   - **Hibrit Giriş:** Telefon eğme (`Accelerometer`) + parmak sürükleme (`Pointer` delta) **aynı anda** çalışır — hem PC Unity editöründe fareyle test edilir hem otobüste telefon sallanırken parmakla kolayca çözülür!
5. **`SahneKurucu.Harita.cs` Dünya 3 Grupları (Bölüm 11–15):**
   - Grup 11 (`harita.b11`): *"Yazlığa Hoş Geldiniz"* (8 seviye, Ege turkuazı `#4BA3B5`)
   - Grup 12 (`harita.b12`): *"Büyükanne Mutfağı"* (8 seviye, güneş sarısı `#E5AE44`)
   - Grup 13 (`harita.b13`): *"Güneşli Avlu"* (8 seviye, mercan `#DF7A5E`)
   - Grup 14 (`harita.b14`): *"Yazlık Festival"* (8 seviye, zeytin yeşili `#729E63`)
   - Grup 15 (`harita.b15`): *"Yıldızlı Yaz Gecesi"* (8 seviye, gece çivit mavisi `#2E3F6B`)
6. **`Zemin.cs` Güncellemesi:**
   - `Veranda`: varsayılan `Tur.Cim`, `VerandaTahta` alt nesneleri `parkeler` (`Tur.Ahsap`), `TasYol` → `taslar` (`Tur.Fayans`).
   - `PlajAvlu`: varsayılan `Tur.Cim` (veya yeni `Ses.Tur.AdimKum` klibi ile yumuşak kum sesi), `IskeleTahta` alt nesneleri `parkeler` (`Tur.Ahsap`).

---

## 1. Dünya 3 Mekanik Stratejisi

### 1.1 Seçilen 5 Yeni Ortak Mekanik (`Mekanik_Havuzu.md`)

| Kod | Yeni Ortak Mekanik | Havuz # | İlk Çıkış | Kullanım (40 seviye içinde) | Ortak Bileşen |
|---|---|---|---|---|---|
| **M3-1** | **Su Kaldırma Kuvveti (Tıpa & Yüzey)** | #12 | **S81** | 81, 88F, 89, 94, 101, 104F, 111, 118, 119, 120F *(10 seviye)* | `SuKaldirma.cs` |
| **M3-2** | **Oyuncak Dedektör / Mıknatıs Taraması** | #23 | **S83** | 83, 88F, 92, 94, 103, 104F, 108, 112F, 116, 120F *(10 seviye)* | `Dedektor.cs` |
| **M3-3** | **Hibrit Denge & Labirent Kutu Eğme** | #14 + #20 | **S85 / S91** | 85, 91, 93, 96F, 99, 103, 105, 107, 110, 112F, 113, 117, 120F *(13 seviye)* | `DengePopUp.cs` *(Kule + 2B Labirent)* |
| **M3-4** | **Dev Gölgeler & Ayna Yansıması** | #9 | **S87 / S97** | 87, 96F, 97, 104F, 106, 109, 115, 120F *(8 seviye)* | `IsikYansima.cs` *(Ayna + Gölge)* |
| **M3-5** | **Radyo / Telsiz Frekansı Ayarlama** | #24 | **S84** | 84, 88F, 96F, 100, 106, 110, 112F, 114, 118, 120F *(10 seviye)* | `KecePopUp` (`PopUpModu.Frekans`) |

*Dünya 4 (Seviye 121–160) için kasada bırakılan havuz mekanikleri:* Kağıt Uçak / Mini Drone (#6), Vakum / Oyuncak Olta (#8), Kaygan ve Yapışkan Zeminler (#11), Ritim & Beşik (#22), Suç Ortaklığı / Köpek (#26).

### 1.2 Dünya 1 & Dünya 2 Mekaniklerinin Yazlık Remiksleri
- **Makas / Bant:** S82, S105, S112F · **Robot Süpürge:** S95, S117 · **Saç Kurutma (`Ufleyici`):** S86, S106 · **Bahçe Hortumu:** S89, S94, S100, S109 · **Kayıt Geri Sarma:** S92, S98, S120F · **Sepetle Yakalama:** S90 *(Altın Bonus #1)* · **Kadran / Vana / Dolum:** S82, S107, S110, S119 · **Gürültü Barı & Fener:** S114, S115, S116 · **Delilleri Karart:** S95 *(20 sn)*, S117 *(Gece 22 sn)* · **Dünya 2 Geri Çağrıları:** Pompa (S94, S102), Fermuar/Kablo (S86, S98, S102, S108, S111), `KAM 1↔2` (S93, S100, S108, S118, S120F), Koku Bulutu (S93, S105, S118), Buhar Silme (S95, S101, S119).

---

## 2. Yeni Ortak C# Mekanik Bileşenleri — Tam Teknik Şartname

> Tüm bileşenler `Assets/_Oyun/Kod/Dunya/Mekanik/` altına eklenir, sonuçlarını `Olaylar.Yayinla(OlayTuru.Dokunuldu, ...)` ile yayınlar, `IBaslangicDurumu` ile `Yerlesim.durum` parametresi alabilir ve `ITestCozum` uygular.

### 2.1 `SuKaldirma.cs` (M3-1 · Su Kaldırma Kuvveti) — **YENİ KOD GEREKİR**
- **Amaç ve Oyuncu Kararı:** Lavabo, küvet, bahçe kovası veya dar sulama borusunun dibinde elin yetişmediği kilitli bir eşya (anahtar, deniz yıldızı, banyo klipsi) vardır. Önce **tıpayı** tahliye yuvasına tak (`tipaYuva`), sonra musluğa dokun (veya `Hortum` ile su tut) → su seviyesi 1,6 sn içinde yükselir ve dipteki nesneyi yüzeye yüzdürür (`kilitli = false`, alınabilir hale gelir!).
- **Alanlar:**
  - `public string tipaKimlik = "tipa"`, `tipaYuva = "gider"`, `suTetikEsya = "musluk"`, `suTetikYer = "acik";` *(Hortumla doluyorsa `AkisHedefi` olayı verilir)*
  - `public string yuzenEsya = "anahtar";` (başta `kilitli = true`, su dibinde görünür/yarı gizli)
  - `public Transform suYuzeyi;` (yarı saydam mavi `Kutu3B` veya disk; `altY` → `ustY` arasında yükselir)
  - `public float altY = 0.05f, ustY = 0.42f;`
- **Davranış:** Tıpa takılmadan su açılırsa su yükselmez, giderden fokurtu sesi (`Ses.Tur.Sur`, düşük perde) + baloncuk çıkar ve `"bosAkar"` yayınlanır (tekrar kapatılıp tıpa takılabilir). Tıpa takılıyken su açılırsa `suYuzeyi` yükselir, `yuzenEsya` suyla birlikte salınarak yüzeye çıkar, kilidi açılır ve `Dokunuldu <kimlik> yuzdu` yayınlanır!
- **Ses & Titreşim:** Su dolarken `Ses.Tur.Sur` (perde yükselir), eşya yüzeye çıkınca `Ses.Tur.Tepki` ("pop!") + `Titresim.Tur.Orta` + su damlası parçacığı.
- **Kenar Durumlar:** S89'da boru tepesinden fırlayan deniz yıldızı doğrudan çocuğun önüne düşüp başarıyı tetikleyebilir (`firlat = true` seçeneğiyle).

### 2.2 `Dedektor.cs` (M3-2 · Oyuncak Metal Dedektör) — **YENİ KOD GEREKİR**
- **Amaç ve Oyuncu Kararı:** Sürüklenebilir (`SurukleEsya`) oyuncak metal dedektörünü odadaki 3–4 şüpheli noktanın (kum tepeciği, kapalı hediye kutusu, yastık, saksı) üstünde gezdirerek hangisinde metal hedef (anahtar, madalyon, kumanda, bayrak direği) olduğunu bulmak!
- **Alanlar:**
  - `public string[] hedefler;` (gerçek metal hedefi barındıran `DokunEsya` kimlikleri, ör. `{"tepe2"}`)
  - `public string[] tuzaklar;` (yanlış açılırsa yaylı palyaço/oyuncak yengeç fırlatan kimlikler, ör. `{"tepe1","tepe3","tepe4"}`)
  - `public float algilamaMenzil = 1.35f, tamYakinlik = 0.38f;`
  - `public Renderer ledIsik; public Transform halkaDalga;` *(Sessiz oynanış için görsel sinyal halkası!)*
- **Davranış:** Dedektör tutulup sürüklenirken (`SurukleEsya.Tutuluyor`) en yakın açılmamış hedefe yatay uzaklık (`Vector3.Distance`) ölçülür:
  - Uzaklık azaldıkça `yakinlik = 1 - Clamp01((d - tamYakinlik) / (algilamaMenzil - tamYakinlik))`.
  - Nabız aralığı `Lerp(0.65f, 0.11f, yakinlik)`. Her nabızda `Ses.Tur.Tik` (perde `0.9 + yakinlik * 0.9`), `Titresim.Tur.Hafif` (güç `0.2 + yakinlik * 0.7`), `ledIsik` rengi yeşilden sarıya → kırmızıya döner ve `halkaDalga` nabız atar!
  - Oyuncu `tamYakinlik` içindeki hedefe dokununca gizli nesne havaya süzülür (`Dokunuldu <hedef> bulundu`).
  - Oyuncu bir tuzak kutuya/tepeciğe dokunursa `TuzakFirlatici` (yaylı keçe palyaço / kurmalı yengeç) *BOİNG!* zıplar (`Dokunuldu <tuzak> tuzakAcildi`).
- **Performans:** `Update` yalnız `esya.Tutuluyor == true` iken çalışır; sıfır raycast, yalnız 3–4 hedefle mesafe karesi karşılaştırması.

### 2.3 `DengePopUp.cs` (M3-3 · Hibrit Sensör + Parmak Denge & 2B Labirent) — **YENİ KOD GEREKİR**
- **Ortak Çekirdek (`KecePopUp` ile aynı dikişli keçe pencere + `Time.timeScale = 0`):** İki mod destekler (`DengeModu.Kule` ve `DengeModu.Labirent`).
- **Göreli Kalibrasyon & Hibrit Giriş:**
  - Açıldığı karede `Accelerometer.current` varsa etkinleştirilir ve başlangıç yerçekimi okuması `refG` olarak saklanır.
  - Her kare (`unscaledDeltaTime`):
    - Sensör sapması: `sensX = Clamp((g.x - refG.x) * 2.8f, -1f, 1f)` (2B labirentte `sensY` de alınır).
    - Parmak sürükleme katkısı: parmak basılıyken ekran deltasından `parmakX / parmakY` üretilir (`±1`).
    - Birleşik giriş: `girdi = Clamp(sens + parmak, -1f, 1f)` — böylece yatakta yan yatarken de PC'de fareyle de pürüzsüz çalışır!

#### Mod A — `DengeModu.Kule` (Sallanan Fincan/Tabak/Tepsi/Fanus Kulesi)
- **Oynanış:** Ortada keçe kule/tepsi grafiği ve üstünde eğim çubuğu (`-45° .. +45°`, orta `±14°` yeşil bölge). Kule küçük doğal bir salınım ivmesiyle devrilmeye eğilimlidir; oyuncu eğim/parmakla ters yöne dengeleyerek **3,5 sn** yeşil bölgede tutar (altta dolan yeşil yıldız halkası).
- **Kaza:** Açı `|aci| > 42°` olursa kule devrilir (`Sonuc(-1)` → `Dokunuldu <olayEsya> devrildi`).
- **Ses & Titreşim:** Kırmızı sınıra yaklaştıkça şıngırtı (`Ses.Tur.Tik`) + uyarı titreşimi; 3,5 sn dolunca `Ses.Tur.Yildiz` + `Dokunuldu <olayEsya> dengelendi`.

#### Mod B — `DengeModu.Labirent` (Şeffaf Kumbara / Oyuncak Kutusu Eğme)
- **Oynanış:** Panel içinde şeffaf keçe kutu/kumbara ve 3–4 basit engelden oluşan temiz bir 2B mini labirent (üstten görünüm, `540 × 540 px`). İçindeki anahtar/pil/vana kolu hafif sürtünmeli 2B top/kapsül fiziğiyle eğim yönüne (`girdiX, girdiY`) kayar. Alttaki/yandaki çıkış deliğine ulaşınca *tık!* dışarı düşer (`Dokunuldu <olayEsya> labirentBitti` ve dünyadaki eşyanın kilidi açılır!).
- **Tuzak (S113):** İsteğe bağlı ikinci nesne (`bilye`) deliğe düşerse gürültü çıkarır ama labirent bozulmaz/uyarı verir.
- **Ses & Titreşim:** Duvara çarpınca hafif plastik tık (`Ses.Tur.CarpmaPlastik`, `Titresim.Tur.Hafif`); delikten düşünce `Ses.Tur.Isilti` + `Titresim.Tur.Orta`.

### 2.4 `IsikYansima.cs` (M3-4 · Ayna Yansıması & Dev Gölge Tiyatrosu) — **YENİ KOD GEREKİR**
- **İki Temiz Mod (60 FPS dostu — ağır gerçek zamanlı gölge/raytracing yok!):**
  1. **`Mod = Ayna` (S87, S96F, S104F, S109):** Pencereden/güneşten gelen saydam altın ışık huzmesi sabit bir açıdan odaya vurur. Oyuncu el aynasına dokundukça (veya döndürdükçe) ayna 4 açıda (`-45°, -15°, +15°, +45°`) *tık!* döner. Doğru açıda yerdeki/duvardaki parlak **ışık noktası** (keçe güneş lekesi + kıvılcım) güvenli oyun alanına düşer → kedi anında ışığa sıçrar, çocuk da kediyle ışık kovalar (`Dokunuldu <kimlik> yansidi`)! Yanlış açıda parlama/göz kamaşması (`yanlisAci`) olur.
  2. **`Mod = Golge` (S97, S106, S115, S120F):** Açık masa lambasının veya fener standının önünde nokta yuva (`lambaOnu`, kabul: küçük oyuncaklar). Oyuncu sevimli bir oyuncağı (`tavsan`, `balina`, `dinozor`) yuvaya koyduğunda karşı duvardaki `Quad` üzerinde o oyuncağın **büyük, yumuşak kenarlı sevimli gölge silueti** `Tween.Scale` ile açılıp hafifçe sallanır (`Dokunuldu <kimlik> golgeAcik`)! Yanlış/dikenli nesne (`kaktus`, `tirmik`) konulursa ürkütücü gölge çıkar (`Dokunuldu <kimlik> kotuGolge` → komik kaza!).
- **Ses & Titreşim:** Ayna dönüşünde `Ses.Tur.Tik`, ışık/gölge tutunca `Ses.Tur.Isilti` + `Titresim.Tur.Orta`.

### 2.5 `KecePopUp` → `PopUpModu.Frekans` (M3-5 · Radyo / Telsiz Frekansı) — **YENİ KOD GEREKİR**
- **Amaç ve Oyuncu Kararı:** Nostaljik yazlık radyosunda veya telsizde yatay frekans sürgüsünü (`Sol..Sag`) kaydırarak üstteki kesikli hedef sinüs dalgasıyla kendi canlı sinüs dalganı üst üste oturt!
- **Görsel (Sessiz Oynanış Tam Destekli):** Ekranda iki dalga görünür — soluk yeşil kesikli **Hedef Dalga** ve parlak turuncu **Oyuncu Dalgası**. İbre hedefe yaklaştıkça dalgalar senkronize olur, parazit azalır ve hoparlör simgesinden müzik notaları çıkar. Hedef bantta (`±0.05`) `0,7 sn` sabit kalınca (veya bırakınca) kilitlenir (`Dokunuldu <olayEsya> frekansTuttu`)!
- **Gizli 2. Kanal (S84):** Opsiyonel `gizliHedef` noktası (ör. `0.22` kuş sesleri, ana hedef `0.78` dondurmacı melodisi) → `Dokunuldu <olayEsya> gizliFrekans` yayınlar!
- **Yanlış Kanal / Tuzak (S100, S114):** Belirli kırmızı tehlike noktasında (`tuzakHedef`, ör. horoz ötüşü veya rock kanalı) bırakılırsa `Dokunuldu <olayEsya> yanlisFrekans` (kaza veya gürültü barı +100!).
- **Ses & Titreşim:** Uzakken hafif radyo hışırtısı (`Ses.Tur.Sur`), yaklaşınca netleşen tık/melodi + `Titresim.Tur.Hafif` → kilitlenince `Ses.Tur.Yildiz`.

---

## 3. Özgün Oda Prefabları, Yazlık Mimari ve Renk Temaları

> **Kullanıcı İlkesi:** Yeni odalar mevcut `Bahce` / iç mekân mimarisinden türetilir ancak kopya olmaz; Ege yazlığı dokusu, kumsal, ahşap veranda, mavi panjur, begonvil, deniz manzarası ve yazlık mobilyalarla tamamen yeni bir dünya hissi verir.

### 3.1 Dünya 3 Yeni Oda Prefabları (`Assets/_Oyun/Prefablar/Oda/`)

#### 1) `Veranda.prefab` — Ege Yazlığı Ahşap Veranda ve Çardak
- **Ölçü & Sınır:** `5,0 × 5,0 m` oynanır alan (`10 × 10 m` dış zemin) · `odaSiniri = (-2.5, 2.5, -2.5, 2.5)`.
- **Kamera:** `(-2.3, 2.5, -2.3)` · `kam.veranda` → `"VERANDA · KAM 7"`.
- **Özgün Mimari (`Bahce`'den farkı):**
  - **Çok Katmanlı Zemin:** Evin önünde `3,8 × 3,4 m` yükseltilmiş (+4 cm basamaklı) **ahşap veranda güvertesi** (`VerandaTahta` tahta aralık çizgili → `Zemin.Tur.Ahsap`), önünde açık krem **taş bahçe yolu** (`TasYol` → `Tur.Fayans`), dış kenarlarda çim ve çakıl bordürü.
  - **Arka Cephe (`+z`, z=2,5):** Beyaz badanalı Ege taşı/sıva ev duvarı, **turkuaz mavi ahşap panjurlu pencere** (açık kanatlı!), mavi ahşap veranda kapısı, pirinç bahçe musluğu ve duvar feneri.
  - **Sağ Kenar (`+x`, x=2,5):** Alçak beyaz taş avlu duvarı üstünde pişmiş toprak saksılar, arka-sağ köşeden yükselen iki ahşap **çardak direği** ve mor-pembe **begonvil çiçek kümeleri** (kamera köşesine gelmez, kadrajı asla kapatmaz).
- **4 Yönde Pastel Manzara (`bahce_ciz.py` uzantısı):** `Veranda_Arka.png` — gümüşi yeşil zeytin ağaçları, uzak turkuaz deniz şeridi, iki minik beyaz yelkenli ve sıcak yaz güneşi.
- **Yuvalar:** `yer` (serbest, `2.4 × 2.4`), `verandaKapiOnu` (`paspas`), `denizlik` (yüksek güvenli).

#### 2) `PlajAvlu.prefab` — Denize Bakan Kumlu Yazlık Avlusu
- **Ölçü & Sınır:** `5,0 × 5,0 m` oynanır alan (`10 × 10 m` kumsal) · `odaSiniri = (-2.5, 2.5, -2.5, 2.5)`.
- **Kamera:** `(-2.3, 2.5, -2.3)` · `kam.plajAvlu` → `"PLAJ AVLU · KAM 8"`.
- **Özgün Mimari (Oyundaki En Farklı Açık Mekân!):**
  - **Zemin:** Sıcak altın sarısı **yumuşak kum zemini** (`Zemin`), sol arkadan sağ öne uzanan 4 adet yıpranmış **ahşap iskele yürüme tahtası** (`IskeleTahta` → `Tur.Ahsap`), kenarlarda küçük deniz yıldızı ve çakıl süsleri.
  - **Arka Sınır (`+z`, z=2,5):** Alçak (`1,05 m`) **mavi-beyaz çizgili ahşap sahil çiti** + bahçe/plaj kapısı, arka sol köşede büyük **mavi-beyaz çizgili plaj şemsiyesi** (gölge verir, kamera açısını kesmez) ve açık hava bahçe duşu / dar sulama borusu köşesi.
  - **Sağ Sınır (`+x`, x=2,5):** Alçak beyaz taş avlu duvarı, üstünde kırmızı-beyaz **can simidi** asılı ahşap iskele direği ve hasır gölgelik.
  - **Oynanışa Hazır Sabit Bölgeler:** `D3_KumTepecigi` yerleşimi için 4 temiz kum düzlüğü ve arka duvarda su bağlantısı.
- **4 Yönde Pastel Manzara (`bahce_ciz.py` uzantısı):** `Plaj_Arka.png` — parlak turkuaz deniz, beyaz dalga köpükleri, uzakta minik deniz fenerli ada, uçan martılar *(gece seviyelerinde IR / ay ışığı altında yakamozlu deniz!)*.
- **Ayak Sesi:** Kumda yumuşak adım (`AdimKum` / `Tur.Cim`), iskele tahtasında `Tur.Ahsap`.

#### 3) 5 Özgün Yazlık İç Oda (Mevcut Prefab + Yazlık `RenkTemasi` + Özgün Dekorlar)
- **`BuyukMutfak`** (`Mutfak.prefab` + `T19` sıcak tereyağı sarısı / bakır tema + hamur masası, reçel rafı, nostaljik radyo, dantel raf örtüsü).
- **`YazlikSalon`** (`Salon.prefab` + `T18` Ege beyaz-mavi tema + büyükannenin porselen vitrini, sallanan koltuk, ayaklı güneş aynası, pikap).
- **`MisafirOda`** (`CocukOdasi.prefab` + `T20` deniz kabuğu / gök mavisi tema + ahşap ranza, şeffaf kumbara/labirent kutusu, deniz haritası tablosu).
- **`YazlikBanyo`** (`Banyo.prefab` + `T17` turkuaz karo tema + derin tıpalı lavabo/küvet, deniz yıldızı aynası).
- **`YazlikAntre`** (`Koridor.prefab` + `T21` hasır / güneşlik tema + plaj çantaları, şnorkel/palet, hasır yolluk).

### 3.2 Dünya 3 Renk Temaları (`T17–T24`)

| Tema | Ad / Kullanım | `duvarA` | `duvarB` | `zemin` | `hali` | `fayans` |
|---|---|---|---|---|---|---|
| **T17** | Ege Turkuazı (Yazlık Banyo) | `(0.74, 0.90, 0.92)` | `(0.95, 0.97, 0.96)` | `(0.88, 0.92, 0.90)` | `(0.96, 0.78, 0.42)` | `(0.58, 0.84, 0.86)` |
| **T18** | Deniz & Keten (Yazlık Salon) | `(0.94, 0.95, 0.92)` | `(0.76, 0.86, 0.92)` | `(0.82, 0.69, 0.52)` | `(0.36, 0.62, 0.78)` | — |
| **T19** | Büyükanne Sarısı (Büyük Mutfak) | `(0.96, 0.88, 0.64)` | `(0.95, 0.92, 0.82)` | `(0.78, 0.56, 0.38)` | `(0.80, 0.44, 0.36)` | `(0.92, 0.84, 0.60)` |
| **T20** | Deniz Kabuğu (Misafir Odası) | `(0.82, 0.89, 0.94)` | `(0.95, 0.90, 0.84)` | `(0.80, 0.66, 0.50)` | `(0.90, 0.56, 0.46)` | — |
| **T21** | Hasır & Mercan (Yazlık Antre) | `(0.95, 0.86, 0.76)` | `(0.92, 0.80, 0.68)` | `(0.72, 0.54, 0.38)` | `(0.42, 0.70, 0.66)` | — |
| **T22** | Begonvil Veranda (Veranda) | `(0.97, 0.96, 0.92)` | `(0.86, 0.91, 0.94)` | `(0.76, 0.58, 0.40)` | `(0.84, 0.38, 0.52)` | — |
| **T23** | Altın Kumsal (Plaj Avlu) | `(0.96, 0.95, 0.90)` | `(0.70, 0.86, 0.94)` | `(0.93, 0.83, 0.60)` | `(0.34, 0.64, 0.80)` | — |
| **T24** | Yakamoz Gecesi (Bölüm 15 Gece) | `(0.52, 0.62, 0.78)` | `(0.62, 0.70, 0.82)` | `(0.48, 0.44, 0.38)` | `(0.44, 0.58, 0.72)` | `(0.54, 0.68, 0.76)` |

---

## 4. Dünya 3 Yeni Blender Modelleri (`esya_modelle.py`) ve Prefab Envanteri

| Prefab (`D3_*`) | Tür / Bileşen | Gerçek Ölçü (m) | Kütle / Fizik | Kır. | `IlgiEtiketleri` | Kullanıldığı Seviyeler |
|---|---|---|---|---|---|---|
| `Esya/D3_LastikTipa` | S (Zincirli lastik/mantar tıpa) | `0,08 × 0,06 × 0,08` (Büyüt 1,5) | 0,08 / Lastik | Hayır | — | 81, 88F, 89, 101, 104F, 111, 118, 119, 120F |
| `Esya/D3_SuKovasiDerin` | `Etkilesimli` + `SuKaldirma` | `0,36 × 0,46 × 0,36` | Sabit | Hayır | `su` | 81, 88F, 104F, 118, 120F |
| `Esya/D3_DarBoru` | `Etkilesimli` + `SuKaldirma` + `AkisHedefi(su)` | `0,22 × 0,72 × 0,22` | Sabit | Hayır | `su` | 89 |
| `Esya/D3_Dedektor` | S + `Dedektor` (LED + halka) | `0,22 × 0,16 × 0,58` | 0,35 / Plastik | Hayır | `oyuncak` | 83, 88F, 92, 94, 103, 104F, 108, 112F, 116, 120F |
| `Esya/D3_KumTepecigi` | D (`DokunEsya`, hedef veya yengeç tuzağı) | `0,42 × 0,18 × 0,42` | Sabit | Hayır | — | 83, 88F, 94, 104F, 112F, 116, 120F |
| `Esya/D3_OyuncakYengec` | S (Kurmalı kırmızı keçe yengeç) | `0,18 × 0,09 × 0,14` | 0,12 / Plastik | Hayır | `oyuncakHayvan` | 83, 88F, 116 |
| `Esya/D3_YayliPalyaco` | Süs/Tuzak (`TuzakFirlatici`, kutudan fırlar) | `0,20 × 0,34 × 0,20` | Sabit | Hayır | — | 92 |
| `Esya/D3_EskiRadyo` | `Etkilesimli` + `PopUpTetik(Frekans)` | `0,34 × 0,24 × 0,16` | Sabit | Hayır | `muzik` | 84, 88F, 96F, 106, 110, 114, 118, 120F |
| `Esya/D3_Telsiz` | `Etkilesimli` + `PopUpTetik(Frekans)` | `0,12 × 0,26 × 0,08` (Büyüt 1,3) | Sabit/S | Hayır | `muzik` | 100, 112F |
| `Esya/D3_FincanKulesi` | `Etkilesimli` + `PopUpTetik(DengeKule)` | `0,34 × 0,52 × 0,34` | Sabit | **Evet** | — | 85, 93, 96F, 105, 110, 112F, 117, 120F |
| `Esya/D3_CamFanus` | `Etkilesimli` + `PopUpTetik(DengeKule)` | `0,36 × 0,34 × 0,36` | Sabit | **Evet** | `balik` | 99 |
| `Esya/D3_Kumbara` | `Etkilesimli` + `PopUpTetik(DengeLabirent)` | `0,28 × 0,24 × 0,22` | Sabit | **Evet** | `kutu` | 91, 103, 107, 113 |
| `Esya/D3_ElAynasi` | `Etkilesimli` + `IsikYansima(Ayna)` | `0,24 × 0,36 × 0,12` | Sabit | Hayır | — | 87, 96F, 104F, 109 |
| `Esya/D3_GolgeLambasi` | `Etkilesimli` + `IsikYansima(Golge)` + `Yuva` | `0,22 × 0,42 × 0,22` | Sabit | Hayır | — | 97, 106, 115, 120F |
| `Oyuncak/D3_PelusTavsan` | S (Gölge tiyatrosu oyuncağı) | `0,16 × 0,26 × 0,14` | 0,12 / Kumas | Hayır | `oyuncakHayvan` | 97, 106 |
| `Oyuncak/D3_PelusBalina` | S (Gölge tiyatrosu + yazlık peluş) | `0,24 × 0,16 × 0,18` | 0,14 / Kumas | Hayır | `oyuncakHayvan`, `su` | 115, 120F |
| `Oyuncak/D3_PlastikTekne` | S (Yüzen oyuncak gemi) | `0,22 × 0,16 × 0,12` | 0,10 / Plastik | Hayır | `su`, `oyuncak` | 81, 86, 111, 112F |
| `Esya/D3_PlajCantasi` | `Etkilesimli` + `PopUpTetik(Fermuar)` | `0,42 × 0,32 × 0,20` | Sabit | Hayır | `kutu` | 86, 98, 108 |
| `Esya/D3_DenizKabugu` | S (Kavanoz / kolye / ses kabuğu) | `0,14 × 0,12 × 0,14` | 0,12 / Seramik | Hayır | `su`, `muzik` | 81, 89, 113 |
| `Esya/D3_GunesSapkasi` | S (Geniş hasır şapka) | `0,36 × 0,14 × 0,36` | 0,08 / Kumas | Hayır | `sapka` | 104F |
| `Mobilya/D3_UyuyanBuyukanne` | `GurultuBari` (Sallanan koltukta uyuyan büyükanne) | `0,95 × 1,10 × 0,95` | Sabit | Hayır | — | 114, 120F |
| `Mobilya/D3_Sezlong` | Mobilya + `Yuva` | `0,75 × 0,55 × 1,75` | Sabit | Hayır | — | 83, 89, 94, 102, 104F, 109 |
| `Mobilya/D3_Ranza` | Mobilya (2 katlı, üst `yuksek`) | `1,05 × 1,75 × 2,00` | Sabit | Hayır | — | 86, 91, 97, 103, 113 |
| `Mobilya/D3_Hamak` | Mobilya (Veranda köşesi) | `2,10 × 0,95 × 0,85` | Sabit | Hayır | — | 82, 88F, 90, 100, 107, 112F, 120F |

---

## 5. Dünya 3 Özet Master Tablosu (Akış & Oda Doğrulamalı)

> **Doğrulama:** S80 (`Ebeveyn`) → S81 (`YazlikBanyo`). Ardışık aynı oda **0**. Bir bölümde aynı oda maks. **2**. Altın Bonus: **S90, S106**. Ters Gün: **S94, S110**. Özel Mod: **S95** *(Delilleri Karart 20 sn)*, **S113–120** *(Yıldızlı Gece IR + S117 Gece Delilleri Karart 22 sn)* + **S100 Özel Dönüm Noktası!**

| # | Dosya Adı (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Z | Özel | Ana Mekanik |
|---|---|---|---|---|---|
| 81 | `D3_81_TipaAnahtar` | Yazlık Banyo A · T17 | 4 | — | **YENİ:** Su Kaldırma (`SuKaldirma`) |
| 82 | `D3_82_LimonataTezgah` | Veranda A · T22 | 4 | — | **REMİKS:** Makas (`Kes`) + Dolum (`Dolum`) |
| 83 | `D3_83_KumdakiDuduk` | Plaj Avlu A · T23 | 5 | — | **YENİ:** Oyuncak Dedektör (`Dedektor`) |
| 84 | `D3_84_BuyukanneRadyo` | Büyükanne Mutfağı A · T19 | 5 | — | **YENİ:** Radyo Frekansı (`Frekans`) |
| 85 | `D3_85_FincanKulesi` | Yazlık Salon A · T18 | 5 | — | **YENİ:** Hibrit Kule Dengesi (`DengePopUp`) |
| 86 | `D3_86_RanzaYelkenli` | Misafir Odası A · T20 | 5 | — | **REMİKS:** Fermuar + Saç Kurutma (`Ufleyici`) |
| 87 | `D3_87_GunesAynasi` | Yazlık Salon B · T18 | 6 | — | **YENİ:** Ayna Yansıması (`IsikYansima`) |
| 88F | `D3_88_IlkGunFinal` | Veranda B · T22 | 7 | F | **FİNAL:** Su Kaldırma + Dedektör + Frekans |
| 89 | `D3_89_DarBoruYildiz` | Plaj Avlu A · T23 | 5 | — | Su Kaldırma + Bahçe Hortumu |
| 90 | `D3_90_MeyveBonus` | Veranda A · T22 | 4 | **BONUS #1** | **REMİKS:** Sepetle Yakalama (`SepetYakala`) |
| 91 | `D3_91_KumbaraLabirent` | Misafir Odası B · T20 | 6 | — | **YENİ:** 2B Labirent Kutu (`DengePopUp`) |
| 92 | `D3_92_DortHediye` | Yazlık Salon A · T18 | 6 | — | Dedektör + Yaylı Palyaço (+ Geri Sar Gizli) |
| 93 | `D3_93_BorekVeranda` | Büyük Mutfak ↔ Veranda (`KAM 1↔2`) · T19 | 6 | — | `KAM 1↔2` + Denge + Koku Bulutu |
| 94 | `D3_94_KumKalesi` | Plaj Avlu B · T23 | 5 | **TERS GÜN #1** | Yardım: Dedektör + Su/Hortum (+ Pompa) |
| 95 | `D3_95_HamurPanik` | Büyükanne Mutfağı A · T19 | 7 | **DELİLLERİ KARART 20s** | Robot Süpürge + Yüz Sil + Cam El İzi Sil |
| 96F | `D3_96_CaySaatiFinal` | Yazlık Salon B · T18 | 8 | F | **FİNAL:** Kule Dengesi + Ayna + Frekans |
| 97 | `D3_97_TavsanGolge` | Misafir Odası A · T20 | 6 | — | **YENİ:** Dev Gölge Tiyatrosu (`IsikYansima`) |
| 98 | `D3_98_PlajCantasi` | Yazlık Antre A · T21 | 6 | — | Kayıt Geri Sar + Fermuar |
| 99 | `D3_99_SallananFanus` | Yazlık Salon A · T18 | 7 | — | Hayvan Yönlendirme + Kule Dengesi |
| 100 | `D3_100_TelsizYuz` | Veranda ↔ Mutfak (`KAM 1↔2`) · T22 | 7 | **100. SEVİYE!** | `KAM 1↔2` + Telsiz Frekans + Hortum |
| 101 | `D3_101_YuzenKilit` | Yazlık Banyo A · T17 | 7 | — | BuharSil + Su Kaldırma |
| 102 | `D3_102_SismeKablo` | Plaj Avlu A · T23 | 7 | — | Dolaşık Kablo + Pompa |
| 103 | `D3_103_YastikDedektor` | Misafir Odası B · T20 | 7 | — | Dedektör + 2B Labirent Kutu |
| 104F | `D3_104_AvluFinal` | Plaj Avlu B · T23 | 8 | F | **FİNAL:** Ayna + Su Kaldırma + Dedektör |
| 105 | `D3_105_RecelDenge` | Büyükanne Mutfağı B · T19 | 7 | — | Kule Dengesi + Koku Bulutu |
| 106 | `D3_106_YazlikBonus` | Yazlık Salon A · T18 | 5 | **BONUS #2** | Çoklu Doğru: Gölge / Frekans / Saç Kurutma |
| 107 | `D3_107_PlajKutuVana` | Veranda A · T22 | 7 | — | 2B Labirent Kutu + Vana |
| 108 | `D3_108_KumsalKacagi` | Yazlık Antre ↔ Veranda (`KAM 1↔2`) · T21 | 7 | — | `KAM 1↔2` + Dedektör + Fermuar |
| 109 | `D3_109_KusBanyosu` | Plaj Avlu A · T23 | 8 | — | Hortum + Ayna Gökkuşağı Yansıması |
| 110 | `D3_110_BuyukannePasta` | Büyükanne Mutfağı A · T19 | 6 | **TERS GÜN #2** | Yardım: Dolum + Kule Dengesi + Frekans |
| 111 | `D3_111_KuvetKablo` | Yazlık Banyo D · T17 | 8 | — | Dolaşık Kablo + Su Kaldırma |
| 112F | `D3_112_PanayirFinal` | Veranda B · T22 | 9 | F | **FİNAL:** Makas + Denge + Dedektör + Frekans |
| 113 | `D3_113_GeceLabirent` | Misafir Odası A · T24 (GECE) | 7 | IR GECE | 2B Labirent Kutu + Gece Lambası |
| 114 | `D3_114_UyuyanBuyukanne` | Yazlık Salon A · T24 (GECE) | 7 | IR GECE | Gürültü Barı + Ninni Frekansı |
| 115 | `D3_115_GeceBalina` | Veranda A · T24 (GECE) | 8 | IR KARANLIK | Fener Taraması + Dev Balina Gölgesi |
| 116 | `D3_116_KaranlikKum` | Plaj Avlu A · T24 (GECE) | 8 | IR KARANLIK | Fener Taraması + Dedektör |
| 117 | `D3_117_GeceDondurma` | Yazlık Salon A · T24 (GECE) | 8 | **DELİLLERİ KARART 22s** | Denge + Robot Süpürge + Yüz Sil |
| 118 | `D3_118_GeceSuKilit` | Büyük Mutfak ↔ Veranda (`KAM 1↔2`) · T24 | 8 | IR GECE | `KAM 1↔2` + Su Kaldırma + Koku Bulutu |
| 119 | `D3_119_GeceDenizalti` | Yazlık Banyo D · T24 (GECE) | 9 | IR GECE | BuharSil + Su Kaldırma + Kadran |
| 120F | `D3_120_TatilFinal` | Veranda ↔ Salon (`KAM 1↔2`) · T24 | 10 | **DÜNYA 3 FİNALİ** | Denge + Dedektör + Su Kaldırma + Gölge + Frekans |

---

## 6. Sahne-Sahne Ayrıntılı Kurulum Şartnamesi (Seviye 81–120)

### Paket 6 · Bölüm 11 — Yazlığa Hoş Geldiniz! (Seviye 81–88)

#### Seviye 81 — Tıpalı Lavabodaki Anahtar (`D3_81_TipaAnahtar.json`)
- **Oda / Tema:** `Banyo.prefab` (Yazlık Banyo), Şekil A, `T17`.
- **Plan:** Deniz kabuklarıyla dolu cam kavanozu (`kavanoz`, kırılgan) tezgâhtan kapmaya gidiyor; emniyetli dolabın anahtarı derin lavabo/kova dibinde (`kilitli = true`)!
- **Yerleşim:** `D3_SuKovasiDerin` (`SuKaldirma`, `tipaYuva="gider"`, `yuzenEsya="anahtar"`), kenarda `D3_LastikTipa` (`tipa`), `musluk` (`DokunEsya`), `KapakliDolap` (`Kilit`), tezgâhta `D3_DenizKabugu` kavanozu, sepette `D3_PlastikTekne` (`tekne`, gizli).
- **Akış:** 1) `Konuldu tipa gider` → 2) `Dokunuldu musluk acik` → `Dokunuldu suKovasi yuzdu` (`anahtar` yüzeye çıkar!) → 3) `anahtar → dolapKilidi`, kavanozu dolaba koyup kapat = `Basari`. **Kaza:** Tıpasız açarsan boşa akar, çocuk kavanozu devirip deniz kabuklarını fayansta kaydırak yapar; `Kirildi kavanoz`. **Gizli (3★):** Su yükseldikten sonra `tekne → suKovasi` → çocuk kaptanlık oynar!
- **İpucu:** 1) `tipa → gider`: *"Lastik tıpayı derin kabın giderine tak."* 2) `musluk`: *"Musluğa dokunup suyu aç: anahtar suyla yüzeye çıkacak!"*

#### Seviye 82 — Limonata Tezgâhı (`D3_82_LimonataTezgah.json`)
- **Oda / Tema:** `Veranda.prefab`, Şekil A, `T22`.
- **Plan:** Büyükannenin dev cam limonata sebilini/sürahisini kucaklayıp "limonata dükkanı" açacak!
- **Yerleşim:** `YnSebil` (üstünde süs kurdelesi bağlı — önce `YnMakas` `Kes` ile çözülür veya altına `YnBardak` konup `Dolum` yapılır), `semsiyeliPipet` (gizli — bardağa takılır).
- **Akış:** 1) `Kes` ile kurdeleyi kes → 2) `bardak → muslukYuvasi` → `Dolum` ile yeşil çizgiye doldur → çocuk alıp içer = `Basari`. **Kaza:** Taşarsa veranda yapış yapış, arılar/kelebekler döner. **Gizli (3★):** `semsiyeliPipet`i dolu bardağa takıp ver → kafe pozu!
- **İpucu:** 1) Makasla sürahi kurdelesini kes · 2) Bardağı altına koyup yeşil çizgide bırakarak limonata doldur.

#### Seviye 83 — Kumdaki Kayıp Düdük (`D3_83_KumdakiDuduk.json`)
- **Oda / Tema:** `PlajAvlu.prefab`, Şekil A, `T23`.
- **Plan:** Hazine bulacağım diye büyükannenin çiçek tarhını kürekle kazmaya gidiyor!
- **Yerleşim:** 4 `D3_KumTepecigi` (`tepe1..4`; `tepe3` içinde kilitli metal korsan madalyonu `madalyon`, `tepe1/2/4` içinde `D3_OyuncakYengec` tuzağı!), şezlong yanında `D3_Dedektor` (`hedefler={"tepe3"}`, `tuzaklar={"tepe1","tepe2","tepe4"}`).
- **Akış:** Dedektörü 4 tepecikte gezdir (`bip-bip-BİİP!` + kırmızı LED) → `tepe3`'e dokun → `madalyon → cocuk` = `Basari`. **Kaza:** Yanlış tepecikten kurmalı oyuncak yengeç fırlar, zaman kaybedip tarha yetişir. **Gizli (3★):** Çıkan `oyuncakYengec → cocuk` (yengeçle yürüyüş yarışı yapar!).
- **İpucu:** *"Oyuncak dedektörü 4 kum tepeciği üstünde gezdir; en hızlı bip sesi gelen tepeciğe dokun ve madalyonu çocuğa ver!"*

#### Seviye 84 — Büyükannenin Eski Radyosu (`D3_84_BuyukanneRadyo.json`)
- **Oda / Tema:** `Mutfak.prefab` (Büyükanne Mutfağı), Şekil A, `T19`.
- **Plan:** Hamur masasından hamur toplarını tavana fırlatmaya hazırlanıyor!
- **Yerleşim:** Rafta `D3_EskiRadyo` (`PopUpModu.Frekans`, `hedef=0.76`, `gizliHedef=0.22`, `tuzakHedef=0.48`), hamur masası, `Kedi`.
- **Akış:** `Dokunuldu radyo frekansTuttu` → dondurmacı melodisi çalar, çocuk paspasta `Dans` eder = `Basari`. **Kaza:** Cızırtılı tuzak kanalda kedi zıplayıp un bulutu kaldırır. **Gizli (3★):** `Dokunuldu radyo gizliFrekans` (kuş sesleri → ikisi de pencereye koşar!).
- **İpucu:** `radyo`: *"Nostaljik radyoya dokun ve ibreyi kaydırarak iki ses dalgasını üst üste oturt!"*

#### Seviye 85 — Porselen Fincan Kulesi! (`D3_85_FincanKulesi.json`)
- **Oda / Tema:** `Salon.prefab` (Yazlık Salon), Şekil A, `T18`.
- **Plan:** Çocuk sehpaya çarpınca 5 katlı fincan ve pasta tabağı kulesi (`D3_FincanKulesi`) sallanmaya başlar!
- **Yerleşim:** Sallanan `D3_FincanKulesi` (`PopUpTetik(DengeKule)`, `olayEsya=kule`, `olayYer=dengelendi`), koltukta dantel `yastik` (gizli — sehpa dibine konur).
- **Akış:** Kuleye dokun → `DengePopUp (Kule)`'de telefonu eğerek veya parmağını kaydırarak ibreyi 3,5 sn yeşil bölgede tut → `dengelendi` = `Basari`. **Kaza:** `devrildi` (şangır şungur porselen + krema buruna!). **Gizli (3★):** Denge öncesi `yastik → sehpaDibi` koy → düşen tek kurabiyeyi yer!
- **İpucu:** `kule`: *"Sallanan fincan kulesine dokun, telefonunu hafifçe eğerek veya parmağını kaydırarak yeşil ortada tut!"*

#### Seviye 86 — Ranzadaki Oyuncak Gemi (`D3_86_RanzaYelkenli.json`)
- **Oda / Tema:** `CocukOdasi.prefab` (Misafir Odası), Şekil A, `T20`.
- **Plan:** Üst ranzadaki babanın maket yelkenlisine sandalyeyle tırmanıyor!
- **Yerleşim:** `D3_Ranza`, `D3_PlajCantasi` (`Fermuar`, içinde `YnSacKurutma`), yerde su leğeninde `D3_PlastikTekne` (`AkisHedefi(hava)`), üst ranzada tuzak maket (`AkisHedefi(hava, tuzak=true)`), dolapta denizci şapkası (`denizciSapka`, gizli).
- **Akış:** 1) Plaj çantasını `Fermuar` ile aç → 2) `Ufleyici` ile leğendeki yelkenliye üfle (`yelkenli yuzdu`) = `Basari`. **Kaza:** Rüzgârı üst ranzadaki makete tutarsan kırılır. **Gizli (3★):** `denizciSapka → cocuk`.
- **İpucu:** *"Plaj çantasının fermuarını aç, üfleyiciyle yerdeki su leğenindeki yelkenliyi yürüt!"*

#### Seviye 87 — Güneş Aynası ve Kedi! (`D3_87_GunesAynasi.json`)
- **Oda / Tema:** `Salon.prefab` (Yazlık Salon), Şekil B, `T18`.
- **Plan:** Büyükannenin örmekte olduğu renkli yün sepetini söküp salonu örümcek ağına çevirecek!
- **Yerleşim:** Güneş huzmesi altında `D3_ElAynasi` (`IsikYansima`, `Mod=Ayna`, doğru açı = `2`), `Kedi`, yün sepeti, masa örtüsü `YnOrtu` + `KucukTop` (gizli).
- **Akış:** Aynaya dokunup çevirerek ışık noktasını halının ortasına düşür (`Dokunuldu ayna yansidi`) → kedi ışığa sıçrar, çocuk yün sepetini bırakıp kediyle oynar = `Basari`. **Kaza:** Yanlış açıda göz kamaşması, çocuk yünü çekip tüm mobilyalara dolar. **Gizli (3★):** Sepeti `Ortu` ile ört + `top → cocuk`.
- **İpucu:** `ayna`: *"Güneş ışığının önündeki aynaya dokunup çevir: ışık noktası halıya düşsün!"*

#### Seviye 88F — Bölüm 11 Finali · İlk Gün Şenliği (`D3_88_IlkGunFinal.json`)
- **Oda / Tema:** `Veranda.prefab`, Şekil B, `T22` (`tur = Zincirleme`).
- **Plan (3 Plan):** 1) Dondurma soğutucusunu açacak (anahtar su kovası dibinde) → 2) Çiçek saksılarını kazacak → 3) Hamak iplerine tırmanacak!
- **Yerleşim:** `D3_SuKovasiDerin` + `D3_LastikTipa` (`SuKaldirma`), `D3_Dedektor` + 3 `D3_KumTepecigi` (metal oyuncak kepçe), `D3_EskiRadyo` (`Frekans`), soğutucu içinde tek meyveli buz çubuğu (gizli).
- **Akış:** 1) Tıpa + su (`SuKaldirma`) → anahtarla soğutucuyu kilitle → 2) `Dedektor` ile kepçeyi bulup kumluğa koy → 3) `Frekans` ile dondurmacı melodisini yakala = `Basari`. **Gizli (3★):** Soğutucudan tek meyveli buz çubuğunu çıkarıp çocuğa ver!
- **İpucu:** 1) Tıpa + suyla anahtarı çıkarıp soğutucuyu kilitle · 2) Dedektörle kepçeyi bul · 3) Radyoda melodiyi yakala.

---

### Paket 7 · Bölüm 12 — Büyükanne Mutfağı ve Plaj (Seviye 89–96)

#### Seviye 89 — Dar Borudaki Deniz Yıldızı (`D3_89_DarBoruYildiz.json`)
- **Oda / Tema:** `PlajAvlu.prefab`, Şekil A, `T23`.
- **Plan:** Dar sulama borusuna düşen deniz yıldızını almak için çite tırmanıyor!
- **Yerleşim:** `D3_DarBoru` (`SuKaldirma`, `firlat=true`, `AkisHedefi(su)`), `D3_LastikTipa`, `YnHortum`, tuzak plaj şemsiyesi (`AkisHedefi(su, tuzak=true)`), şezlong altında deniz kabuğu kolyesi (gizli).
- **Akış:** 1) Borunun alt deliğine `tipa` tak → 2) `Hortum` ile içine su tut → deniz yıldızı fışkırıp çocuğun önüne düşer = `Basari`. **Kaza:** Tıpasız su ayakkabıları ıslatır; şemsiye ters döner. **Gizli (3★):** Deniz kabuğu kolyesini ver.
- **İpucu:** *"Boru deliğine tıpayı tak, sonra hortumla içine su tutup deniz yıldızını çıkar!"*

#### Seviye 90 — Bonus! Yazlık Meyve Yağmuru (`D3_90_MeyveBonus.json`) · **ALTIN BONUS #1**
- **Oda / Tema / Özel:** `Veranda.prefab`, Şekil A, `T22`, `ozel = Bonus` (+1 İpucu + Çift Konfeti!).
- **Plan:** Çocuk çardak/salıncak üstünden (`sabitBaslangic=true`) 5 yazlık eşyayı (karpuz dilimi, reçel kavanozu [kırılgan], şeftali, seramik kâse [kırılgan], kavun) fırlatıyor!
- **Yerleşim:** `YnHasirSepet` (`SepetYakala`, yazlık set).
- **Akış:** `Dokunuldu sepet hepsiTutuldu` → `Basari`. **Kaza:** Kırılgan kavanoz/kâse yere düşer.
- **İpucu:** *"Piknik sepetini kaydırarak atılan meyveleri ve kavanozları havada yakala!"*

#### Seviye 91 — Şeffaf Kumbara Labirenti! (`D3_91_KumbaraLabirent.json`)
- **Oda / Tema:** `CocukOdasi.prefab` (Misafir Odası), Şekil B, `T20`.
- **Plan:** Bahçe kapısı anahtarını şeffaf domuzcuk kumbaraya atmış; şimdi kumbarayı yere vurup kırmaya gidiyor!
- **Yerleşim:** `D3_Kumbara` (`DengePopUp` Labirent Modu, içinde `anahtar`), `B3_KapiKilidi`, çekmecede plastik oyuncak paralar (gizli).
- **Akış:** 1) Kumbaraya dokun → `DengePopUp (Labirent)`'te eğerek/kaydırarak anahtarı delikten düşür (`labirentBitti`) → 2) Anahtarla kapıyı kilitle = `Basari`. **Kaza:** Kumbara kırılır, bozuk para yağmuru! **Gizli (3★):** Plastik paraları kumbaraya atıp çocuğa ver.
- **İpucu:** *"Kumbaraya dokun, eğerek veya parmağını kaydırarak anahtarı delikten düşür ve kapıyı kilitle!"*

#### Seviye 92 — Dört Hediye & Yaylı Palyaço (`D3_92_DortHediye.json`)
- **Oda / Tema:** `Salon.prefab` (Yazlık Salon), Şekil A, `T18`.
- **Plan:** Büyükannenin torunlara hazırladığı 4 kapalı hediye kutusunu yırtıp açacak; birinde müzik kutusunun metal kurma anahtarı var!
- **Yerleşim:** 4 `HediyeKutusu` (3'ünde `D3_YayliPalyaco` tuzağı, 1'inde metal kurma anahtarı), `D3_Dedektor`, `MuzikKutusu`, opsiyonel `KayitGeriSar` (gizli hızlı yol).
- **Akış:** `Dedektor` ile 4 kutuyu tara → *BİİP!* kutusunu açıp anahtarla müzik kutusunu kur = `Basari`. **Kaza:** Yanlış kutudan yaylı palyaço *BOİNG!* fırlar! **Gizli (3★):** `KayitGeriSar` ile kutuyu dedektörsüz ilk saniyede aç!
- **İpucu:** *"Dedektörü 4 hediye kutusu üstünde gezdir, metal anahtarı bulup müzik kutusunu kur!"*

#### Seviye 93 — Sıcak Börek & Veranda Rüzgârı (`D3_93_BorekVeranda.json`)
- **Oda / Tema:** `Mutfak.prefab` + `D2_YanOda` (Veranda `KAM 2`), `T19`, `kamera2Adi = "VERANDA · KAM 2"`.
- **Plan:** Mutfakta (`KAM 1`) sıcak börek tepsisini masa kenarından çekip devirecek!
- **Yerleşim:** `KAM 1`: sallanan `D3_FincanKulesi` (börek tepsisi, `DengePopUp`), fırın eldiveni + tek poğaça (gizli). `KAM 2`: dondurma arabası zili + çilek sepeti + `D2_MasaVantilator` (`KokuBulutu`).
- **Akış:** 1) `KAM 1`'de `DengePopUp` ile tepsiyi merkeze sabitle → 2) `KAM 2`'de zili çal + çilek `KokuBulutu` yolla = `Basari`. **Kaza:** Tepsi devrilirse börekler kedinin kucağına düşer. **Gizli (3★):** Fırın eldiveniyle tek poğaçayı tabakta çocuğa ver.
- **İpucu:** 1) Sallanan tepsiyi dengele · 2) KAM 2'ye geçip zili çal ve çilek kokusunu yolla.

#### Seviye 94 — Ters Gün: Büyükannenin Kum Kalesi! (`D3_94_KumKalesi.json`) · **TERS GÜN #1**
- **Oda / Tema / Özel:** `PlajAvlu.prefab`, Şekil B, `T23`, `ozel = TersGun`.
- **Plan (İyilik):** Büyükanneye kocaman bir kum kalesi yapıyor ama kovası kuru ve bayrağı kumda kayıp!
- **Yerleşim:** `D3_Dedektor` + 3 `D3_KumTepecigi` (teneke kale bayrağı), `YnHortum` + `BahceKova`, sönük yüzme simidi + `D2_ElPompasi` (gizli), tuzak kuru kale (`AkisHedefi(su, tuzak=true)`).
- **Akış:** 1) `Dedektor` ile teneke bayrağı bulup kaleye dik → 2) `Hortum` ile kovayı doldurup çocuğa ver = `Basari`. **Kaza:** Hortumu doğrudan kaleye tutarsan kum çorbası! **Gizli (3★):** Simidi `Pompa` ile şişirip kaleye hendek süsü yap.
- **İpucu:** *"Dedektörle kumdaki bayrağı bulup dik, sonra kovayı suyla doldurup çocuğa ver!"*

#### Seviye 95 — Delilleri Karart! Hamur & Reçel Paniği (`D3_95_HamurPanik.json`) · **ÖZEL MOD**
- **Oda / Tema / Özel:** `Mutfak.prefab` (Büyükanne Mutfağı), Şekil A, `T19`, **`anneSure = 20f`**.
- **Plan:** Her yer un/hamur kırıntısı, pencerede reçelli el izi, çocuğun yüzü pembe reçel; **Büyükanne 20 sn'de bahçeden dönüyor!**
- **Yerleşim:** `YnRobotSupurge` + 4 `YnKirinti`, `YnPecete` + `YnYuzSilme`, `D2_BuharliCam` (reçel el izi), `KosulBirlestir`, aşçı şapkası/önlük (gizli).
- **Akış:** Süpürge + Yüz Sil + Pencere Sil 20 sn içinde biter = `Basari`. **Gizli (3★):** Aşçı şapkasını giydir → büyükanne sevinçten uçar!
- **İpucu:** *"Süpürgeyle hamurları temizle, çocuğun yüzünü ve camdaki reçel izini sil!"*

#### Seviye 96F — Bölüm 12 Finali · Büyükanne Çay Saati (`D3_96_CaySaatiFinal.json`)
- **Oda / Tema:** `Salon.prefab` (Yazlık Salon), Şekil B, `T18` (`tur = Zincirleme`).
- **Plan (3 Plan):** 1) Kurabiye kulesi sallanıyor → 2) Örgü yün sepetine gider → 3) Antika gramofona tırmanacak!
- **Yerleşim:** `D3_FincanKulesi` (`DengePopUp`), `D3_ElAynasi` (`IsikYansima`), `D3_EskiRadyo` (`Frekans`), dikiş kutusu renkli keçe düğmeleri (gizli).
- **Akış:** 1) `DengePopUp` ile kuleyi sabitle → 2) `IsikYansima` ayna ışığıyla kedi+çocuğu çek → 3) `Frekans` ile vals/ninni aç = `Basari`. **Gizli (3★):** Renkli keçe düğmeleri ipe dizme oyunu olarak ver.
- **İpucu:** 1) Kuleyi dengele · 2) Aynayla halıya ışık yansıt · 3) Radyoda ninni frekansını yakala.

---

### Paket 8 · Bölüm 13 — Güneşli Avlu ve Gölge Oyunları (Seviye 97–104)

#### Seviye 97 — Dev Tavşan Gölge Tiyatrosu! (`D3_97_TavsanGolge.json`)
- **Oda / Tema:** `CocukOdasi.prefab` (Misafir Odası), Şekil A, `T20`.
- **Plan:** Öğle uykusu yerine duvar saatini söküp tırmanacak!
- **Yerleşim:** Perde (`DokunEsya`), `D3_GolgeLambasi` (`IsikYansima`, `Mod=Golge`, `lambaOnu` yuvası), `D3_PelusTavsan`, tuzak `Kaktus`, küçük dinozor + şapka (gizli).
- **Akış:** Perdeyi çek, lambayı yak, `pelusTavsan → lambaOnu` → karşı duvarda dev sevimli tavşan gölgesi = `Basari`! **Kaza:** `kaktus → lambaOnu` (dikenli gölge → yastık savaşı!). **Gizli (3★):** Dinozor + şapkayı koy → "Şapkalı Dev Dinozor"!
- **İpucu:** *"Perdeyi çek, masa lambasını yak ve peluş tavşanı lambanın önüne koy!"*

#### Seviye 98 — Plaj Çantası Firarı (`D3_98_PlajCantasi.json`)
- **Oda / Tema:** `Koridor.prefab` (Yazlık Antre), Şekil A, `T21`.
- **Plan:** Tek başına plaja kaçacak; anahtarı kedi 4 sn önce 3 plaj çantasından birine düşürmüş!
- **Yerleşim:** `KayitGeriSar`, 3 renkli `D3_PlajCantasi` (`Fermuar`; 2'sinden deniz topu fırlayıp zaman yer, 1'inde `anahtar`), `B3_KapiKilidi`, `B3_AnahtarAskisi`, şnorkel+palet (gizli).
- **Uygulanan (2026-12-31):** kedi anahtarı ağzıyla ayakkabı kutusuna bırakır; çizme ve sırt çantası boş çıkar (GDD "Geri sarma").
- **Akış:** 1) `KayitGeriSar` ile doğru çantayı gör → 2) `Fermuar` ile açıp anahtarı al → 3) Kapıyı kilitle, anahtarı as = `Basari`. **Gizli (3★):** Şnorkel+paleti çocuğa ver (halıda "yüzer"!).
- **İpucu:** *"Kaydı geri sarıp anahtarın hangi çantaya düştüğünü gör, fermuarını açıp kapıyı kilitle."*

#### Seviye 99 — Sallanan Akvaryum & Kedi (`D3_99_SallananFanus.json`)
- **Oda / Tema:** `Salon.prefab` (Yazlık Salon), Şekil A, `T18`.
- **Plan:** Kedi cam balık fanusunun kenarında, çocuk koşuyor — fanus tehlikeli biçimde sallanıyor!
- **Yerleşim:** `D3_CamFanus` (`DengePopUp`, `onKosulEsya=kedi` rafta değilse kedi patisiyle sallar!), `Kedi`, `Yumak`, yüksek raf, kurmalı oyuncak balık + su leğeni (gizli).
- **Akış:** 1) `yumak → yuksekRaf` (kedi fanustan iner) → 2) `DengePopUp` ile fanusu dökmeden sabitle = `Basari`. **Kaza:** Kedi inmeden dengelersen su sıçraması (balık yan kaba atlar!). **Gizli (3★):** Kurmalı balığı leğene bırak.
- **İpucu:** *"Önce yumağı yüksek rafa koyup kediyi indir, sonra sallanan fanusu dengele!"*

#### Seviye 100 — 100. Seviye Özel! Telsizden Büyükanne Sesi (`D3_100_TelsizYuz.json`)
- **Oda / Tema:** `Veranda.prefab` + `D2_YanOda` (Büyükanne Mutfağı `KAM 2`), `T22`, `kamera2Adi = "MUTFAK · KAM 2"`.
- **Plan:** 100. Seviye şöleni! Verandada (`KAM 1`) bahçe musluğuyla misafir masasını sulayacak; masada telsiz var!
- **Yerleşim:** `KAM 1`: alıcı telsiz, `YnHortum`, "100" çiçek panosu (`AkisHedefi(su)`), 100. seviye parti düdüğü (gizli). `KAM 2`: verici `D3_Telsiz` (`PopUpModu.Frekans`, tuzak horoz kanalı!).
- **Akış:** 1) `KAM 2`'de telsizde `Frekans` eşleştir → büyükannenin *"Kurabiyeler çıktı!"* sesi duyulur → 2) `KAM 1`'de çocuk içeri koşarken hortumla "100" çiçek panosunu sula = `Basari` (özel 100. seviye konfeti!). **Kaza:** Yanlış frekansta horoz öter → musluk sonuna kadar açılır. **Gizli (3★):** Parti düdüğünü ver.
- **İpucu:** *"KAM 2'ye geçip telsiz frekansını eşleştir, sonra verandadaki 100 çiçek panosunu sula!"*

#### Seviye 101 — Yüzen Banyo Kilidi (`D3_101_YuzenKilit.json`)
- **Oda / Tema:** `Banyo.prefab` (Yazlık Banyo), Şekil A, `T17`.
- **Plan:** Lavanta banyo tuzlarını dökmeye tırmanıyor; çocuk kilidi klipsi küvet giderinde, tıpa ise buharlı camdaki ipucunda!
- **Yerleşim:** `D2_BuharliCam` (`BuharSil` → tıpanın çekmecesini gösterir), `D3_LastikTipa`, küvet (`SuKaldirma`, `yuzenEsya="klips"`), kilitli dolap, 3 lastik ördek (gizli).
- **Akış:** 1) Duş camını `BuharSil` ile sil → 2) Tıpayı alıp küvete tak + suyu aç (`SuKaldirma`), yüzen klipsle dolabı kilitle = `Basari`. **Gizli (3★):** 3 ördeği küvete diz.
- **İpucu:** *"Buharlı camı silip tıpayı bul, küvete takıp suyu aç ve çıkan klipsle dolabı kilitle."*

#### Seviye 102 — Şişme Yatak & Dolaşık Kablo (`D3_102_SismeKablo.json`)
- **Oda / Tema:** `PlajAvlu.prefab`, Şekil A, `T23`.
- **Plan:** Elektrikli şişirme makinesiyle güneş şemsiyesi altındaki plaj yatağını patlatana kadar şişirecek!
- **Yerleşim:** `D2_UcluPriz` (`Kablo`: elektrikli pompa vs fıskiye vs ışık), `D2_ElPompasi` + sönük yüzme simidi (`Pompa`), ana şalter (bedelli).
- **Akış:** 1) `Kablo` ile elektrikli pompa fişini çek → 2) `Pompa` ile küçük simidi tam şişirip çocuğa ver = `Basari`. **Kaza:** Dev yatak patlayıp şemsiyeyi uçurur. **Bedelli:** Ana şalter (`karartir`).
- **İpucu:** *"Önce elektrikli pompanın fişini çek, sonra el pompasıyla küçük simidi şişirip ver."*

#### Seviye 103 — Yastık Altı Dedektör Avı (`D3_103_YastikDedektor.json`)
- **Oda / Tema:** `CocukOdasi.prefab` (Misafir Odası), Şekil B, `T20`.
- **Plan:** Pencereden büyükannenin cam serasına oyuncak uçak fırlatacak; pencere anahtarı 4 yastık/sandıktan birindeki şeffaf kutuda!
- **Yerleşim:** 4 yastık/sandık (1'inde `D3_Kumbara` şeffaf labirent kutusu içinde `anahtar`), `D3_Dedektor`, `Sv8PencereKolu`, iniş pisti örtüsü (gizli).
- **Akış:** 1) `Dedektor` ile şeffaf kutuyu bul → 2) `DengePopUp (Labirent)` ile anahtarı düşür → 3) Pencereyi kilitle = `Basari`. **Gizli (3★):** Halıya iniş pisti örtüsü ser!
- **İpucu:** *"Dedektörle şeffaf kutuyu bul, kutuyu eğip anahtarı çıkar ve pencereyi kilitle."*

#### Seviye 104F — Bölüm 13 Finali · Büyük Avlu Şovu (`D3_104_AvluFinal.json`)
- **Oda / Tema:** `PlajAvlu.prefab`, Şekil B, `T23` (`tur = Zincirleme`).
- **Plan (3 Plan):** 1) Süs küpüne taş atacak → 2) Kova dibindeki anahtara uzanacak → 3) Güneş kremiyle resim yapacak!
- **Yerleşim:** `D3_ElAynasi` (`IsikYansima`), `D3_SuKovasiDerin` + `D3_LastikTipa` (`SuKaldirma`), `D3_Dedektor` + 3 `D3_KumTepecigi` (düdük), `D3_GunesSapkasi` + oyuncak dürbün (gizli).
- **Akış:** 1) `IsikYansima` ayna ışığıyla kum köşesine çek → 2) `SuKaldirma` anahtarla güneş kremi çantasını kilitle → 3) `Dedektor` ile düdüğü bulup ver = `Basari`. **Gizli (3★):** Güneş şapkası + dürbünü ver ("korsan gözcü"!).
- **İpucu:** 1) Aynayla ışık yansıt · 2) Tıpa + suyla anahtarı çıkar · 3) Dedektörle düdüğü bulup ver.

---

### Paket 9 · Bölüm 14 — Yazlık Festival ve Misafirlik (Seviye 105–112)

#### Seviye 105 — Reçel Kavanozu Dengesi & Koku (`D3_105_RecelDenge.json`)
- **Oda / Tema:** `Mutfak.prefab` (Büyükanne Mutfağı), Şekil B, `T19`.
- **Plan:** Üst üste dizilmiş 4 reçel kavanozunun en alttakini çekmeye gidiyor!
- **Yerleşim:** Sallanan 4'lü kavanoz kulesi (`DengePopUp`), fırında sıcak elmalı turta + `D2_MasaVantilator` (`KokuBulutu`), `YnKoliBandi` + `MtfElma` (gizli).
- **Akış:** 1) `DengePopUp` ile kuleyi sabitle → 2) Sıcak turtayı açıp `KokuBulutu` yolla = `Basari`. **Kaza:** Gökkuşağı reçel gölü! **Gizli (3★):** Kavanoz önüne `Bant` bariyeri + elma ver.
- **İpucu:** *"Kavanoz kulesini dengele, sonra fırındaki sıcak turtayle odaya koku yay!"*

#### Seviye 106 — Bonus! Yazlık Gösteri (`D3_106_YazlikBonus.json`) · **ALTIN BONUS #2**
- **Oda / Tema / Özel:** `Salon.prefab` (Yazlık Salon), Şekil A, `T18`, `ozel = Bonus` (+1 İpucu + Çift Konfeti!).
- **Plan:** Guguklu duvar saatine tırmanmaya hazırlanıyor — 3 neşeli yoldan biri yeter!
- **Yerleşim:** `D3_GolgeLambasi` + `D3_PelusTavsan` (`golgeAcik`), `D3_EskiRadyo` (`frekansTuttu`), `YnSacKurutma` + `D2_Firilak` (`hava`).
- **Akış (Herhangi biri = `Basari`):** Dev tavşan gölgesi **VEYA** çocuk şarkısı **VEYA** rüzgârgülü! **Kaza:** Guguk kuşu fırlayıp şapkasına konar.
- **İpucu:** *"Gölge tiyatrosu, radyo ya da rüzgârgülü: biriyle çocuğu oyalaman yeter!"*

#### Seviye 107 — Şeffaf Plaj Kutusu & Tıpa (`D3_107_PlajKutuVana.json`)
- **Oda / Tema:** `Veranda.prefab`, Şekil A, `T22`.
- **Plan:** Veranda fıskiyesini açıp kuruyan çarşafları ıslatacak; vana kolu şeffaf deniz kabuğu kutusunda!
- **Yerleşim:** `D3_Kumbara` (şeffaf deniz kabuğu kutusu, `DengePopUp` Labirent → `muslukKolu`), `B2_SuVanasi` (`Vana`), `B4_Carsaf` + `CamasirSepeti` (gizli).
- **Akış:** 1) `DengePopUp (Labirent)` ile vana kolunu çıkar → 2) Musluğa takıp `Vana` ile kapat = `Basari`. **Gizli (3★):** Çarşafları hızla sepete topla → çocuk fıskiyede güvenle oynar!
- **İpucu:** *"Şeffaf kutuyu eğerek vana kolunu çıkar, musluğa takıp suyu kapat."*

#### Seviye 108 — Bavul & Kumsal Kaçağı (`D3_108_KumsalKacagi.json`)
- **Oda / Tema:** `Koridor.prefab` (Yazlık Antre) + `D2_YanOda` (Veranda `KAM 2`), `T21`, `kamera2Adi = "VERANDA · KAM 2"`.
- **Plan:** Antrede (`KAM 1`) kapı açık; anahtarı kedi veranda (`KAM 2`) saksılarına saklamış!
- **Yerleşim:** `KAM 1`: `B3_KapiKilidi`, açık `D3_PlajCantasi` (`Fermuar`), dolapta oyuncak dürbün (gizli). `KAM 2`: 4 saksı + `D3_Dedektor` (1'inde `anahtar`, diğerlerinde oyuncak kurbağa!).
- **Akış:** 1) `KAM 2`'de `Dedektor` ile anahtarı bul → 2) `KAM 1`'de kapıyı kilitle + çantayı `Fermuar` ile kapat = `Basari`. **Gizli (3★):** Oyuncak dürbünü ver.
- **İpucu:** *"KAM 2'de dedektörle saksıdaki anahtarı bul, sonra antrede kapıyı kilitle ve çantayı fermuarla!"*

#### Seviye 109 — Güneş Aynası & Kuş Banyosu (`D3_109_KusBanyosu.json`)
- **Oda / Tema:** `PlajAvlu.prefab`, Şekil A, `T23`.
- **Plan:** Kuş yemliğini devirip süs havuzuna kum dökecek!
- **Yerleşim:** Yüksek kuş banyosu (`AkisHedefi(su)`), `YnHortum`, `D3_ElAynasi` (`IsikYansima`, `onKosul` kuş banyosu doluysa çitte gökkuşağı yansıması!), `D2_RuzgarCani` + kuş yemi (gizli).
- **Akış:** 1) `Hortum` ile kuş banyosunu doldur → 2) `IsikYansima` ile aynayı suya çevirip çitte gökkuşağı yarat = `Basari`. **Gizli (3★):** Rüzgâr çanını salla + kuş yemini eline ver.
- **İpucu:** *"Hortumla kuş banyosunu doldur, sonra aynayı suya çevirip çitte gökkuşağı yansıt!"*

#### Seviye 110 — Ters Gün: Büyükannenin Doğum Günü Pastası (`D3_110_BuyukannePasta.json`) · **TERS GÜN #2**
- **Oda / Tema / Özel:** `Mutfak.prefab` (Büyükanne Mutfağı), Şekil A, `T19`, `ozel = TersGun`.
- **Plan (İyilik):** Büyükanneye 3 katlı çilekli yaz pastası ve müzik sürprizi hazırlıyor ama krema taşmak üzere, pasta sallanıyor!
- **Yerleşim:** Krema kabı (`Dolum`), sallanan 3 katlı pasta (`DengePopUp`), `D3_EskiRadyo` (`Frekans`), çekmecede alevsiz keçe mum (gizli).
- **Akış:** 1) `Dolum` kremayı doldur → 2) `DengePopUp` pastayı sabitle → 3) `Frekans` "İyi ki doğdun!" melodisi = `Basari`. **Gizli (3★):** Alevsiz keçe mumu pastaya tak!
- **İpucu:** *"Kremayı taşırmadan doldur, 3 katlı pastayı dengele ve radyoda doğum günü melodisini aç!"*

#### Seviye 111 — Tıpalı Küvet & Dolaşık Kablo (`D3_111_KuvetKablo.json`)
- **Oda / Tema:** `Banyo.prefab` (Yazlık Banyo), Şekil D, `T17`.
- **Plan:** Işıklı gemiyi dolu küvete atmak üzere ama saç kurutma kablosu tezgâhta prize takılı sarkıyor!
- **Yerleşim:** `D2_UcluPriz` (`Kablo`: saç kurutma vs banyo lambası!), küvet (`SuKaldirma` + `D3_LastikTipa`, içinden güvenli `D3_PlastikTekne` ve `LastikOrdek` yüzer), sigorta (bedelli).
- **Akış:** 1) `Kablo` ile saç kurutma fişini çek → 2) `SuKaldirma` ile yüzen ördek ve plastik tekneyi çocuğa ver = `Basari`. **Kaza:** Fiş çekilmeden suya yaklaşırsa sigorta *pıt!* atar. **Bedelli:** Banyo sigortası (`karartir`).
- **İpucu:** *"Önce saç kurutmanın fişini çek, sonra tıpayı takıp küvetten güvenli ördek ve tekneyi ver!"*

#### Seviye 112F — Bölüm 14 Finali · Yazlık Panayır Akşamı (`D3_112_PanayirFinal.json`)
- **Oda / Tema:** `Veranda.prefab`, Şekil B, `T22` (`tur = Zincirleme`).
- **Plan (3 Plan):** 1) Süs feneri kurdelesine asılacak → 2) Sallanan limonata kulesine çarpacak → 3) Kumlukta kaybolan tekne kumandasını bulamayınca çite tırmanacak!
- **Yerleşim:** Fener kurdelesi (`YnMakas`, `Kes`), limonata kulesi (`DengePopUp`), `D3_Dedektor` + 3 `D3_KumTepecigi` (`D3_Telsiz` kumandası → `Frekans` ile havuzdaki `D3_PlastikTekne`yi sürer!), pikap (gizli).
- **Akış:** 1) `Kes` feneri yukarı kaldır → 2) `DengePopUp` kuleyi sabitle → 3) `Dedektor` kumandayı bul + `Frekans` tekneyi çalıştır = `Basari`. **Gizli (3★):** Büyükanne pikabından yazlık melodi aç!
- **İpucu:** 1) Fener kurdelesini kes · 2) Limonata kulesini dengele · 3) Dedektörle kumandayı bulup frekansını ayarla.

---

### Paket 10 · Bölüm 15 — Yıldızlı Yaz Gecesi (Seviye 113–120 · `gece = true`)

#### Seviye 113 — Yıldızlı Gece Labirenti (`D3_113_GeceLabirent.json`)
- **Oda / Tema:** `CocukOdasi.prefab` (Misafir Odası), Şekil A, `T24`, `gece = true`.
- **Plan:** Gece ranzadan inip balkona çıkacak; yıldızlı gece lambasının pili şeffaf labirent kutusunda (yanında gürültülü bilye var)!
- **Yerleşim:** `D3_Kumbara` (`DengePopUp` Labirent, `pil` + tuzak bilye), gece lambası (`Pil` yuvası), yastık altında `D3_DenizKabugu` (gizli).
- **Akış:** `DengePopUp (Labirent)` ile pili çıkar → gece lambasına takıp yak → tavan yıldızlarla dolar = `Basari`. **Gizli (3★):** Deniz kabuğunu çocuğun kulağına ver (dalga sesi!).
- **İpucu:** *"Şeffaf kutuyu eğip pili çıkar, gece lambasına takıp yak!"*

#### Seviye 114 — Büyükanne Uyuyor! (`D3_114_UyuyanBuyukanne.json`)
- **Oda / Tema:** `Salon.prefab` (Yazlık Salon), Şekil A, `T24`, `gece = true`.
- **Plan:** Büyükanne sallanan koltukta uyukluyor (`D3_UyuyanBuyukanne`, `GurultuBari`); çocuk yerdeki teneke davula ve rüzgâr çanına gidiyor!
- **Yerleşim:** `D3_UyuyanBuyukanne`, plaj havlusu (`minder`), hasır sandık, gıcırtılı davul + çan, `D3_EskiRadyo` (`Frekans`: ninni vs cızırtılı rock kanalı!), örgü battaniye (gizli).
- **Akış:** Havluyu serip oyuncakları sessizce sandığa kapat + radyoda `Frekans` ile dalga/ninni kanalını yakala = `Basari`. **Kaza:** Rock kanalı barı anında 100 yapar! **Gizli (3★):** Örgü battaniyeyi omuzlarına ver.
- **İpucu:** *"Havluyu serip gürültülü oyuncakları sandığa kapat, sonra radyoda ninni frekansını ayarla!"*

#### Seviye 115 — Gece Gölge Tiyatrosu! (`D3_115_GeceBalina.json`)
- **Oda / Tema:** `Veranda.prefab`, Şekil A, `T24`, `gece = true` + `KaranlikOda`.
- **Plan:** Elektrik yok; karanlıktan korkup çit kapısından bahçeye kaçmaya gidiyor!
- **Yerleşim:** `Sv8Fener` + `Pil`, karanlıkta `D3_PelusBalina` ve tuzak bahçe tırmığı, masa üstünde `D3_GolgeLambasi` standı (`IsikYansima` Gölge), ateşböceği kavanozu (gizli).
- **Akış:** Fenerle karanlıkta peluş balinayı bul → stand + balina (`IsikYansima`) → çardak perdesinde dev dost balina gölgesi = `Basari`! **Kaza:** Tırmık koyarsan ürkütücü gölge. **Gizli (3★):** Ateşböceği fenerini bulup ver.
- **İpucu:** *"Fenerle peluş balinayı bul, masa standının önüne koyup dev balina gölgesi oluştur!"*

#### Seviye 116 — Karanlık Kumda Dedektör! (`D3_116_KaranlikKum.json`)
- **Oda / Tema:** `PlajAvlu.prefab`, Şekil A, `T24`, `gece = true` + `KaranlikOda`.
- **Plan:** Kumda unuttuğu ışıklı robotu ararken büyükannenin cam fenerlerini devirecek!
- **Yerleşim:** `Sv8Fener`, `D3_Dedektor`, 4 `D3_KumTepecigi` (1 ışıklı robot, 1 gizli korsan pusulası, 2 oyuncak yengeç).
- **Akış:** Fenerle tara + `Dedektor` ile ışıklı robotun gömülü olduğu tepeciği *bip-bip-BİİP!* bulup çocuğa ver = `Basari`. **Gizli (3★):** 2. metal nesneyi (korsan pusulası!) bulup ver.
- **İpucu:** *"Fenerle kumsalı aydınlat, dedektörle ışıklı robotu bulup çocuğa ver!"*

#### Seviye 117 — Gece Dondurma Paniği! (`D3_117_GeceDondurma.json`) · **ÖZEL MOD**
- **Oda / Tema / Özel:** `Salon.prefab` (Yazlık Salon), Şekil A, `T24`, `gece = true`, **`anneSure = 22f`**.
- **Plan:** Çocuk gece dondurma kaşıklamış: kırıntılar halıda, çay tepsisi kenarda sallanıyor, yüzü çikolata; **Büyükanne 22 sn'de merdivende!**
- **Yerleşim:** Sallanan `D3_FincanKulesi` (`DengePopUp`), `YnRobotSupurge` + 4 `YnKirinti`, `YnPecete` + `YnYuzSilme`, `KosulBirlestir`, battaniye (gizli).
- **Akış:** Tepsi Denge + Süpürge + Yüz Sil 22 sn içinde biter = `Basari`. **Gizli (3★):** Kâseyi sakla + battaniye ört!
- **İpucu:** *"Tepsiyi dengele, kırıntıları robot süpürgeyle çek ve çocuğun yüzünü sil!"*

#### Seviye 118 — Gece Kurabiye & Su Kilidi (`D3_118_GeceSuKilit.json`)
- **Oda / Tema:** `Mutfak.prefab` + `D2_YanOda` (Veranda `KAM 2`), `T24`, `gece = true`.
- **Plan:** Mutfakta (`KAM 1`) kurabiye dolabına tırmanıyor; veranda (`KAM 2`) kapısı aralık ve anahtar veranda kovasında!
- **Yerleşim:** `KAM 2`: `D3_SuKovasiDerin` + `D3_LastikTipa` (`SuKaldirma` → `anahtar`). `KAM 1`: veranda kapı kilidi, sıcak papatya çayı/süt + `D2_MasaVantilator` (`KokuBulutu`), `D3_EskiRadyo` (gizli).
- **Akış:** 1) `KAM 2`'de tıpa + suyla anahtarı çıkar → 2) `KAM 1`'de kapıyı kilitle + sıcak süt/papatya `KokuBulutu` aç = `Basari`. **Gizli (3★):** Mutfak radyosunda `Frekans` ile ninni aç!
- **İpucu:** *"KAM 2'de tıpa ve suyla anahtarı çıkar, mutfakta kapıyı kilitleyip sıcak süt kokusu yay."*

#### Seviye 119 — Gece Denizaltısı & Ayna Kodu (`D3_119_GeceDenizalti.json`)
- **Oda / Tema:** `Banyo.prefab` (Yazlık Banyo), Şekil D, `T24`, `gece = true`.
- **Plan:** Küvette köpük fırtınası başlatıp dolaptaki makasla kâğıt gemi kesecek!
- **Yerleşim:** `D2_BuharliCam` (`BuharSil` → kadran açısı), küvet (`SuKaldirma` + `tipa` → kilit anahtarı), `PopUpTetik(Kadran)` dolap, yumuşak bornoz/havlu, hazır kâğıt gemi (gizli).
- **Akış:** 1) Aynayı `BuharSil` ile sil → 2) `SuKaldirma` ile anahtarı çıkar → 3) Dolabı `Kadran` ile kilitle ve bornozu ver = `Basari`. **Gizli (3★):** Hazır kâğıt gemiyi kuru lavabo üstünde çocuğa ver.
- **İpucu:** *"Aynayı silip kadran simgesini gör, suyla anahtarı çıkar, dolabı kilitle ve bornozu ver."*
- **Yeni akış (kullanıcı onayı 2026-12-28, S51 gibi):** buğulu aynaya komik surat çizilir → çocuk aynada 7,5 sn surat yapar (`oyalanma`) → bu sırada makinenin kadranı **görünür kilit simgesine** çevrilir (gizli ayar yok) → çocuk makineye gider, kapağı açamaz (makas içeride) → kovaya döner (tıpa + vana → tekne) → tekneyi ver = Başarı. Surat bitince kadran çevrilmediyse çocuk makineye döner (`geri`), varırsa kaza `kadranKopuk`.

#### Seviye 120F — DÜNYA 3 BÜYÜK FİNALİ · Yıldızların Altında! (`D3_120_TatilFinal.json`)
- **Oda / Tema:** `Veranda.prefab` + `D2_YanOda` (Yazlık Salon `KAM 2`), `T24`, `gece = true`, `tur = Zincirleme`.
- **Plan (3 Aşamalı Büyük Yazlık Finali):** Tatilin son gecesi! 1) Verandada (`KAM 1`) sallanan hatıra kavanozları masasına koşuyor → 2) Kumsal kapısına gidiyor ama tıpa kumda, anahtar su kovasında! → 3) Büyükanne `KAM 2` salonda uyuklarken (`GurultuBari`) karanlık firarı!
- **Yerleşim:** `KAM 1` (Veranda): sallanan `D3_FincanKulesi` (hatıra kavanozları, `DengePopUp`), `D3_Dedektor` + 3 `D3_KumTepecigi` (`tipa`), `D3_SuKovasiDerin` (`SuKaldirma` → `anahtar`), kapı kilidi, `FinalKutlama`. `KAM 2` (Yazlık Salon): `D3_UyuyanBuyukanne` (`GurultuBari`), `D3_GolgeLambasi` + `D3_PelusBalina` (`IsikYansima`), `D3_EskiRadyo` (`Frekans`), `KayitGeriSar` (kedinin sakladığı aile fotoğraf albümü — gizli!).
- **Akış:**
  1. **`"kavanoz"`:** Kavanoz kulesini `DengePopUp` ile dengele → `"kapi"`.
  2. **`"kapi"`:** `Dedektor` ile kumdan tıpayı bul → `SuKaldirma` ile kovadan anahtarı çıkarıp kapıyı kilitle → `"uyku"`.
  3. **`"uyku"`:** `KAM 2`'de fener/lamba önüne balinayı koy (`IsikYansima` dev balina gölgesi) **VE** radyoda `Frekans` ile ninni dalgasını yakala → büyükanneyle yan yana uyur → **`FinalKutlama`** = **Başarı!**
- **Gizli (3★):** 3. adımda `KayitGeriSar` ile kedinin sakladığı aile fotoğraf albümünü bulup çocuğa ver → albümü kucaklayıp büyükanneye gülümser!
- **İpucu:** 1) Hatıra kavanozlarını dengele · 2) Dedektörle tıpayı bulup suyla anahtarı çıkar, kapıyı kilitle · 3) KAM 2'de balina gölgesi aç ve radyoda ninniyi yakala.

---

## 7. Dünya 3 Meta Ev Odaları — `EvIcerik.cs` Spesifikasyonu

`EvIcerik.cs` içine 2 yeni `EvOdasi` eklenir (adadaki `konum` çapraz olarak `+ (15, 15)` eklenerek dizilir):

### Oda 5 (Seviye 81–100): Yazlık Veranda (`Veranda.asset` — 16×14 L Çardaklı Teras, Toplam 49★)
- **Renkler:** `duvar = (0.96, 0.95, 0.90)`, `zemin = (0.78, 0.62, 0.44)`, `cati = (0.34, 0.60, 0.72)` (Ege mavisi çardak çatısı).
- **ASCII Şekil (`16 × 14`):** 8 arka sıra tam (`################`), 6 ön sıra L kesim (`##########......`).

| kimlik | adTr | Prefab Yolu (`Assets/_Oyun/Prefablar/`) | Fiyat | `EvYuzey` | Çapa / Üstüne |
|---|---|---|---|---|---|
| `hamak` | Ahşap hamak | `Mobilya/D3_Hamak` | 8★ | Zemin | **Çapa** |
| `masa` | Çardak masası | `Mobilya/Masa` | 6★ | Zemin | Üst: Evet |
| `sezlong` | Şezlong | `Mobilya/D3_Sezlong` | 6★ | Zemin | — |
| `sebil` | Limonata sebili | `Mobilya/YnSebil` | 6★ | Zemin \| Üst | — |
| `havuz` | Şişme havuz | `Esya/D2_SismeHavuz` | 4★ | Zemin | — |
| `bank` | Bahçe bankı | `Mobilya/BahceBanki` | 4★ | Zemin | Üst: Evet |
| `saksi` | Büyük saksı | `Mobilya/B4_BuyukSaksi` | 4★ | Zemin | — |
| `yemlik` | Kuş yemliği | `Esya/D2_KusYemligi` | 3★ | Duvar \| Zemin | — |
| `can` | Rüzgâr çanı | `Esya/D2_RuzgarCani` | 2★ | Duvar | — |
| `top` | Plaj topu | `Oyuncak/BahceTopu` | 2★ | Zemin | — |
| `sulama` | Sulama kabı | `Esya/B3_SulamaKabi` | 2★ | Zemin \| Üst | — |
| `sepet` | Hasır sepet | `Esya/YnHasirSepet` | 2★ | Zemin | — |

### Oda 6 (Seviye 101–120): Çatı Katı & Hobi Odası (`CatiKati.asset` — 16×12 Köşeli Tavan Arası, Toplam 51★)
- **Renkler:** `duvar = (0.88, 0.78, 0.64)`, `zemin = (0.64, 0.46, 0.30)`, `cati = (0.64, 0.36, 0.26)`.
- **ASCII Şekil (`16 × 12`):** 4 arka sıra girintili (`..############..`), 8 ön sıra tam (`################`).

| kimlik | adTr | Prefab Yolu (`Assets/_Oyun/Prefablar/`) | Fiyat | `EvYuzey` | Çapa / Üstüne |
|---|---|---|---|---|---|
| `tezgah` | Çalışma tezgâhı | `Mobilya/D2_CalismaTezgahi` | 8★ | Zemin | **Çapa**, Üst: Evet |
| `sandik` | Antika sandık | `Mobilya/B5_OyuncakSandigi` | 6★ | Zemin | Üst: Evet |
| `radyo` | Nostaljik radyo | `Esya/D3_EskiRadyo` | 6★ | Üst | — |
| `gemi` | Maket gemi | `Esya/D2_MaketGemi` | 6★ | Üst | — |
| `koltuk` | Sallanan koltuk | `Mobilya/Koltuk` | 6★ | Zemin | — |
| `hali` | Yuvarlak halı | `Mobilya/OvalHali` | 4★ | Zemin | Üst: Evet |
| `tahta` | Kara tahta | `Esya/D2_KaraTahta` | 4★ | Duvar | — |
| `ayna` | El aynası | `Esya/D3_ElAynasi` | 3★ | Üst | — |
| `dedektor` | Oyuncak dedektör | `Esya/D3_Dedektor` | 2★ | Zemin \| Duvar | — |
| `kumbara` | Kumbara | `Esya/D3_Kumbara` | 2★ | Üst | — |
| `harita` | Duvar tablosu | `Mobilya/Tablo` | 2★ | Duvar | — |
| `balina` | Peluş balina | `Oyuncak/D3_PelusBalina` | 2★ | Zemin \| Üst | — |

---

## 8. Paket Bazlı Üretim ve Doğrulama Runbook'u (Paket 6–10)

Her 8'lik paket (`81–88`, `89–96`, `97–104`, `105–112`, `113–120`) için sıralı kontrol listesi:
1. **Paket 6 (81–88):** Önce `SuKaldirma`, `Dedektor`, `DengePopUp (Kule)`, `IsikYansima (Ayna)`, `KecePopUp (Frekans)` bileşenleri + `Veranda.prefab` & `PlajAvlu.prefab` (+ `Veranda_Arka.png` / `Plaj_Arka.png`) + `D3_*` Blender modelleri (önizleme onayıyla!) üretilir.
2. **Paket 7 (89–96):** `DengePopUp` 2B Labirent modu + 8 JSON.
3. **Paket 8 (97–104):** `IsikYansima` Dev Gölge projeksiyon modu + S100 Özel + 8 JSON.
4. **Paket 9 (105–112):** Çapraz remiksler + 8 JSON.
5. **Paket 10 (113–120):** Gece paketi + `D3_UyuyanBuyukanne` + Büyük Final + Meta Ev Oda 5–6 (`EvIcerik.cs`) + 8 JSON.
6. **Her Paket Sonunda Zorunlu Doğrulama:**
   - `SeviyeMetni.Iceri(...)` ile tüm yeni JSON'ları `.asset` ve `BolumListesi`'ne aktar.
   - `python -I Araclar/Dil/dil_cikar.py` → `ceviri_paket.py cikar/aktar` (11 dil tam) → CJK/Kiril için `Yaramaz/Dil yazı tiplerini üret`.
   - **`Yaramaz/Seviye denetimi`** → **0 hata**.
   - Play modunda `SeviyeTest.Ac(81..120)` + `ITestCozum` + kaza + gizli yol testi + `DengePopUp` hem PC fare hem mobil sensör göreli kalibrasyon kontrolü.
   - `GDD.md` ölçek tablosu + `Yaramazlik_Kutuphanesi.md` güncellemesi + temiz yerel `git commit`.
