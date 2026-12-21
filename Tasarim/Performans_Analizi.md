# Mischief at Home — Performans Optimizasyonu Analizi

**Tarih:** 2026-12-21  
**Kapsam:** 182 çalışma zamanı C# dosyası (~30.251 satır), `Oyun_EvKamerasi.unity`, URP/Kalite/Fizik/Ses/Player ayarları, 271 doku, 309 FBX, 119 ses klibi, 104 malzeme, prefablar, `Resources` ve `Addressables`.  
**Not:** Bu belge salt-okuma denetim bulguları ve somut uygulama önerilerini içerir; hiçbir kod, sahne veya varlık dosyasına müdahale edilmemiştir.
**Uygulama durumu:** ✅ = yapıldı (paket ve tarih yanında). Kararlar: kullanıcı 2026-12-21 (paket 1 GPU/kademe, paket 2 sızıntı/GC/fizik, paket 3 varlıklar, paket 4 arayüz mimarisi, paket 5 kullanılmayan paketler).

---

## 1. Hâlihazırda İyi Kurulmuş Olanlar (Dokunulmaması Gereken Güçlü Temel)

- **Çalışma zamanı kodu:** `using System.Linq` kullanımı `0`; `MaterialPropertyBlock` (12 yer) ve `Parca.Boya` paylaşımlı renk malzemesi deseni (SRP Batcher uyumlu); `Cocuk` hareketleri `Update()` yerine `PrimeTween`; `Saydamlastirici` `SphereCastNonAlloc` ile 10 Hz çalışıyor; `Kutu3B` ve `Kece` `Update()` metotları `#if UNITY_EDITOR` içinde.
- **Render / Bellek omurgası:** `Mobile_RPAsset` üzerinde `HDR=0`, `MSAA=1 (off)`, `RenderScale=0.8`, `1024 px` tek kaskat sert gölge, `ShadowDistance=12`, `SRPBatcher=1`, `NativeRenderPass=1`, `RequireDepthTexture=0`, `RequireOpaqueTexture=0`.
- **Varlık yönetimi:** 304/304 bölüm prefabı `Addressables` altında (çiftleme yok); CJK/RU fontları isteğe bağlı PAD/ODR paketlerine ayrılmış; 2 müzik dosyası `Streaming` (`loadType=2`); 3B sesler 10 kaynaklı havuzda (`Ses.cs`); Android hedefi yalnızca ARM64 ve Vulkan + GLES3.

---

## 2. Öncelik 1 — GPU ve Post-Processing (En Yüksek FPS / Isınma / Pil Kazancı)

### 2.1. `SampleSceneProfile.asset` üzerinde her kare çalışan 6-iterasyon HQ Bloom + FXAA + Çift Volume
- **Konumlar:**
  - `Assets/Settings/Mobile_RPAsset.asset` (satır 26, 54–85, 95)
  - `Assets/Settings/SampleSceneProfile.asset` (satır 13–49, 60–77, 95–134)
  - `Assets/_Oyun/Sahneler/Oyun_EvKamerasi.unity` (`AnaKamera`: `m_Antialiasing: 1` [FXAA], `KameraEfekti.asset`, `AgirCekimEfekti.asset`)
  - `Assets/_Oyun/Kod/Kamera/GeceGorusu.cs` (satır 26–69)
- **Tespit:**
  - `Mobile_RPAsset`'te `m_SupportsHDR: 0` (LDR) olmasına rağmen varsayılan volume profili `SampleSceneProfile.asset` içinde **`Bloom` (`active: 1`, `highQualityFiltering: 1`, `maxIterations: 6`, `skipIterations: 0`, `downscale: Half`)**, `Tonemapping` ve `Vignette` **Düşük kademe cihazlar dâhil her kare** çalışıyor. Mobil TBDR GPU'larda 6 iterasyonlu bicubic High-Quality Bloom 10–12 ek tam/mip pass ve yüksek bellek bant genişliği tüketir.
  - Sahnede ayrıca `AnaKamera`'da **`FXAA` (`m_Antialiasing: 1`)** açık, `KameraEfekti.asset`'te ikinci bir `Vignette` + `LensDistortion` + `ColorAdjustments` aktif. Gece bölümlerinde `GeceGorusu.cs` buna ek olarak ikinci bir `Bloom` ve `GeceBalonKamerasi` (Overlay kamera) açıyor.
  - `Mobile_RPAsset.asset`'te kullanılmayan URP özellikleri açık bırakılmış: `m_SupportsLightCookies: 1`, `m_SupportsLightLayers: 1`, `m_MixedLightingSupported: 1`, `m_ReflectionProbeBlending: 1`, `m_ReflectionProbeBoxProjection: 1`, `m_SupportDataDrivenLensFlare: 1`, `m_SupportScreenSpaceLensFlare: 1`, `m_StoreActionsOptimization: 0` (Auto/Store).
- **Öneri:**
  1. ✅ (paket 1, 2026-12-21: `highQualityFiltering 0`, `downscale Quarter`, `maxIterations 5`; gece Bloom'u aynı ayarı devralır; önce/sonra görüntü aynı) `SampleSceneProfile.asset` içinde gündüz LDR `Bloom`'unu kapat (veya gerekliyse `highQualityFiltering: 0`, `downscale: Quarter`, `maxIterations: 3` yap). `GeceGorusu.cs` içindeki `Bloom`'da da `highQualityFiltering.Override(false)` ve `maxIterations.Override(3)` kullan.
  2. ✅ (paket 1: MSAA açık kademede kamera FXAA'sı kapanır, öbürlerinde FXAA; `Performans.KenarYumusat`) `AnaKamera`'daki `FXAA`'yı `Performans.Dusuk` ve `Orta` kademelerde kapat; `Yuksek` kademede `2x MSAA` zaten açıldığı için FXAA+MSAA çakışmasını kaldır.
  3. ✅ (paket 1: + `SupportsTerrainHoles 0`) `Mobile_RPAsset.asset`'te kullanılmayan URP özelliklerini kapat (`LightCookies`, `LightLayers`, `MixedLighting`, `ReflectionProbeBlending/BoxProjection`, `LensFlare`) ve `m_StoreActionsOptimization = Discard (1)` yap (shader varyant sayısını, ilk kare shader takılmalarını ve TBDR bant genişliğini azaltır).
  4. (yapılmadı: paket kapsamı dışı) `SampleSceneProfile` ile `KameraEfekti.asset` arasındaki çift `Vignette` bindirmesini tek profilde birleştir.

### 2.2. `Performans.Olc()` zayıf GPU'lu 6–8 GB RAM Android cihazları `Yuksek` kademeye atıyor
- **Konum:** `Assets/_Oyun/Kod/Cekirdek/Performans.cs` (satır 37–88, 106–118)
- **Tespit:**
  - `Olc()` yalnızca `systemMemorySize` (`< 3500` Düşük, `< 6000` Orta, `>= 6000` Yüksek) ve çekirdek sayısına bakıyor. Giriş/orta seviye birçok Android telefon (Adreno 610, Mali-G52, PowerVR vb.) 6–8 GB RAM ile geliyor ve doğrudan `Yuksek` (`renderScale = 1.0`, `2x MSAA`) kademesine düşüyor.
  - `Izleyici` (adaptif kare süresi izleyicisi) yalnızca `Dusuk` kademede açıldığı için (`if (Dusuk && izleyici == null)`), `Orta` veya `Yuksek` kademede kasan cihazlar kendini aşağı çekemiyor.
  - `KademeAyarla()` tekrar çağrıldığında [L63](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Cekirdek/Performans.cs#L63)'te üretilen önceki `kopya` URP varlığı `Destroy` edilmiyor.
- **Öneri:**
  - ✅ (paket 1: Yüksek → Orta kalıcı, çizim ölçeği 0,65 oturum boyu, en son seviye boyu 30 kare; ayrıca menü/harita/panolarda 30, oyunda ve Evim'de 60 kare; tam ekran opak örtü — yükleme ekranı, anne sinematik çekimi — altında dünya kamerası çizmez) `Izleyici`'yi tüm kademelerde aktif et; 3 sn ortalaması >19 ms olduğunda `Yuksek → Orta` (MSAA kapat, `renderScale 0.8`), hâlâ >20 ms ise `renderScale 0.65` ve en son `30 FPS` kademeli düşüş uygula.
  - ✅ (paket 1) Yeni `kopya` URP varlığı oluşturmadan önce eski runtime kopyasını `Object.Destroy` et.

---

## 3. Öncelik 1 — Açılış Süresi, UI / Canvas ve Overdraw

### 3.1. `Oyun_EvKamerasi.unity` tek sahnede `11,98 MB` ve `5.857 GameObject` (`4.885`'i `HaritaEkrani`)
- **Konumlar:**
  - `Assets/_Oyun/Sahneler/Oyun_EvKamerasi.unity`
  - `Assets/_Oyun/Kod/Arayuz/Kece.cs` (satır 30–80)
  - `Assets/_Oyun/Kod/Arayuz/HaritaEkrani.cs`
- **Ölçülen sahne bileşenleri:**
  - `5.857 GameObject` (`4.301` aktif flag, `1.473` efektif aktif) · `5.848 RectTransform` · `4.569 CanvasRenderer` · `4.268 Image` · `1.200 Kece` (`1.201 Golge` + `1.201 Govde` + `1.200 Dikis`) · `298 TMP_Text` · `49 Canvas` · `34 GraphicRaycaster` · `855 RaycastTarget=ON`.
  - Bu yükün **`4.885` GameObject'i sadece `HaritaEkrani`** altında (`1.187`'si sahne açılışında efektif aktif!).
- **Buna eşlik eden 3 UI darboğazı:**
  1. **`Kece.OnEnable()` her açılışta `Kur()` çalıştırıyor (`Kece.cs:30-46`):** Her `SetActive(true)` sırasında `transform.Find` ×3, `SetSiblingIndex` ×3, `GetComponent<Image>` ×3, `SetActive(dikis/golge)` ve `pixelsPerUnitMultiplier` atamaları yapılıyor. Harita/dünya sekmesi açıldığında yüzlerce `Kece` aynı karede Canvas'ı kirletip ağır rebuild üretiyor.
  2. **`Image.Type.Tiled` + 855 aktif `RaycastTarget` (`Kece.cs:42-44`):** Hem `Govde` hem `Dikis` `Tiled` kullanıyor (döşemeli ızgara çok fazla UI üçgeni üretir) ve tüm `Kece` nesnelerinde (tıklanamayan dekoratif kart/rozet/yol noktaları dâhil) `govde.raycastTarget = true` zorlanıyor.
  3. **34 adet `GraphicRaycaster`:** Tıklanmayan salt-gösterim alt Canvas'larda bile raycaster açık.
- **Öneri:**
  - ✅ (paket 4: parçalar ve imza kaydedilir — imza artık kalıcı karma, `System.HashCode` her açılışta başka tohumluydu; etkinleşince imza tutarsa kurulmaz, yalnız boyut değiştiyse uydurulur. Dokunuş: kaydırılan listedeki süs keçeler (yol noktası, yama, madalyon, düğme/makara süsü) kapalı, listede dokunuş alan bileşeni olan ve liste dışındaki keçeler açık — liste dışında eski davranış korunur, panolar arkadaki dünyaya dokunuş geçirmez; `KeceDugme` gövdesi her zaman açık. Sahnede 984 → 183 hedef. `Tiled` → `Sliced` yapılmadı: dikiş/keçe dokusu döşemeyle tekrar ediyor, görünüm bozulur. Sahne için menü: `Yaramaz/Performans/Arayüz keçelerini ve dokunuş hedeflerini kaydet`) `Kece.cs`: `golgeIm`, `govde`, `dikisIm` alanlarını `[SerializeField]` yap; `OnEnable()`'da `govde != null && imza == Imza()` ise `Kur()`'u atla. `govde.raycastTarget` varsayılanını `false` yap, yalnızca `KeceDugme` içerenlerde `true` olsun (`855 → ~180`). Mümkün yerlerde `Image.Type.Tiled` yerine `Sliced` kullan.
  - ✅ (paket 4: üç dünyanın yolları `Resources/Arayuz/HaritaIcerik.prefab`'da — Addressables yerine Resources: tek prefab, her açılışta gerekli, en basit ve güvenli yol; harita ilk açılınca bir kez kurulur ve yerinde kalır. Kabuk — başlık, geri, sekmeler, albüm rozeti — sahnede. Sahne 12,56 → 2,56 MB, sahne nesnesi 6.537 → 1.718, keçe 1.203 → 164. Prefabı `Yaramaz/Entegrasyon/Haritayı yeniden kur (dünyalar)` üretir; yeni bölüm eklenince yine o menü) `HaritaEkrani`: 3 dünyanın harita içeriklerini sahneden çıkarıp **Addressables prefabı** olarak harita açıldığında yükle (veya 120 düğümü *virtualized scroll* havuzuyla oluştur). Bu değişiklik tek başına sahneyi `12 MB → ~1–2 MB`, nesne sayısını `5.857 → ~600` seviyesine indirir ve soğuk açılışı ciddi hızlandırır.
  - ✅ (paket 4, kısmen: 34 → 33. Kapalı duran `KameraFiltresi` ışın atıcısı silindi. Kalanların hepsinin altında dokunuş alan öğe ya da dokunuşu dünyaya geçirmemesi gereken pano var — takvim kutularınınki kaldırılırsa kutuya dokunuş panonun karartmasına düşer; kaldırılmadı) Sadece etkileşimli panellerde `GraphicRaycaster` bırak (`34 → ~10`).

### 3.2. `Dil.cs` Türkçe dışı dillerde açılışta `1,29 MB` CSV'nin tüm 11 sütununu ayrıştırıyor
- **Konum:** `Assets/_Oyun/Kod/Cekirdek/Dil.cs` (satır 82–119)
- **Tespit:** `CsvOku()` tek bir dil için 1,29 MB `Resources/Dil/Arayuz.csv` dosyasındaki tüm 11 sütunu `List<List<string>>` içine ayrıştırıyor; açılışta on binlerce geçici `string` ve `List` GC tahsisi oluşturuyor.
- ✅ (paket 4: `Dil.SutunOku` yalnız anahtar ve seçili dil sütununu toplar; 11 dilin hepsinde eski ayrıştırmayla birebir aynı tablo (2.027 anahtar), dil değişimi ~15–20 ms) **Öneri:** `CsvOku()` içinde yalnızca 0. sütun (anahtar) ve hedef dil sütununu sakla (diğer sütunları `StringBuilder` oluşturmadan atla) ya da derleme zamanında dil başına ayrı küçük `.txt/.json` dosyaları üret.

---

## 4. Öncelik 1 — Seviye Yükleme Süresi (`BolumYoneticisi.Kur`)

### 4.1. Her bölüm açılışında senkron `NavMesh` inşa + 840 noktalık `BaslangicSec` taraması
- **Konum:** `Assets/_Oyun/Kod/Akis/BolumYoneticisi.Kurulum.cs` (`YolHaritasiKur`: satır 272–295; `BaslangicSec`: satır 323–412; `HaliOturt`: satır 117–188)
- **Tespit:**
  1. `YolHaritasiKur()` her kurulumda (aynı bölüme **"Yeniden dene"** dendiğinde bile) `14×2.2×14 m` sabit sınırda `0.05 m` voksel boyutuyla (`280×280` ızgara) ana iş parçacığında **senkron** `NavMeshBuilder.BuildNavMeshData` çağırıyor. Normal bir oda `5×5 m` (`14×14 m`'nin yalnızca **%13**'ü).
  2. `BaslangicSec()` (`sabitBaslangic == false` olan bölümlerde) `0.15 m` ızgarayla (**5×5 m odada ~840 aday nokta**) `NavMesh.SamplePosition` + `Physics.Linecast` + `NavMesh.CalculatePath` döngüsü çalıştırıyor; ilk taramada uygun yer bulunmazsa [L406](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Akis/BolumYoneticisi.Kurulum.cs#L406)'da bu tarama adım adım tekrarlanıyor.
  3. Aynı yükleme karesinde `HaliOturt()` içinde `Physics.SyncTransforms()`, yerleşim başına `GetComponentsInChildren<Renderer>()` + 5 `Collider.Raycast` ve `OdaBirlestir()` içinde `StaticBatchingUtility.Combine` ardışık koşuyor.
- **Öneri:**
  - ✅ (paket 2, 2026-12-21: toplanan yol kaynaklarının + sınırın özeti aynıysa fırınlama atlanır; Yeniden dene, Tekrar ve menü penceresinden aynı bölüme giriş) **Aynı bölüm tekrarında (`Veri == v`):** Oda ve statik mobilyalar değişmediyse `eskiYolVerisi` yeniden kullanılsın, `BuildNavMeshData` atlanılsın.
  - ✅ (paket 2: odaSiniri + yan oda kutuları + çocuğun verilen yeri, 0,6 m pay, eski 14x14 kutuyla sınırlı) **`YolHaritasiKur()` sınırını daralt:** Sabit `14×14 m` yerine bölümün gerçek `odaSiniri` (+ varsa `yanOdalar` kutusu) + `0.5 m` pay kullan (~5–7× daha az voksel). Gerekirse `voxelSize = 0.06–0.07` veya `UpdateNavMeshDataAsync` değerlendir.
  - ❌ (kullanıcı kararı: yapılmayacak, başlangıçtaki değişkenlik bilinçli) **`BaslangicSec()`'i editörde fırınla:** Seçilen başlangıç koordinatını ve açısını editör aracıyla 120 `BolumVerisi` asset'ine önceden yaz → çalışma zamanındaki 840 noktalık `Linecast + CalculatePath` taraması `0 ms`'ye iner.
  - (yapılmadı: paket kapsamı dışı) `HaliOturt()` içinde yeniden kullanılabilir `List<Renderer>` tamponu kullan (`GetComponentsInChildren(tampon)`).

---

## 5. Öncelik 2 — Çalışma Zamanı Fizik, CPU ve Bellek Sızıntısı Riskleri

### 5.1. Fizik Çarpışma Matrisi %100 açık + `BakeCollisionMeshes = 0`
- **Konumlar:**
  - `ProjectSettings/DynamicsManager.asset` (satır 12, 20)
  - `ProjectSettings/ProjectSettings.asset` (`bakeCollisionMeshes: 0`)
  - `ProjectSettings/TimeManager.asset` (`Maximum Allowed Timestep: 0.1`)
- **Tespit:** `m_LayerCollisionMatrix` tüm 32 katmanda tamamen açık (`ffff...ffff`); `UI`, `Arayuz`, `Yakindan`, `Ignore Raycast` katmanları bile fizik motorunda çarpışma çifti olarak değerlendiriliyor. `bakeCollisionMeshes: 0` olduğu için 29 `MeshCollider` çalışma zamanında CPU'da pişiriliyor.
- **Öneri:**
  - ✅ (paket 2: yalnız Default, TransparentFX, Ignore Raycast, Water ve gece balon katmanı (10) kendi aralarında çarpışır; UI, Arayuz, Yakindan ve boş katmanlar hiçbir şeyle) Çarpışma matrisinde `UI`, `Arayuz`, `Yakindan` katmanlarının tüm çarpışmalarını kapat; statik oda parçaları için ayrı katman tanımlayıp statik↔statik çarpışmasını kapat.
  - ✅ (paket 2) `PlayerSettings → Prebake Collision Meshes` (`bakeCollisionMeshes = 1`) aç.
  - ✅ (paket 2: MaxTimestep 0,05; çözücü yinelemesi değişmedi) `Maximum Allowed Timestep: 0.1 → 0.05` (düşük FPS'te fizik döngüsü sarmalını önlemek için); `Performans.Dusuk` cihazlarda `Physics.defaultSolverIterations = 4` değerlendirilebilir.

### 5.2. Sıcak yol GC tahsisleri ve çalışma zamanı malzeme/mesh sızıntıları
- ✅ (paket 2: `ListedeVar` IndexOf ile, `Iceriyor` da; tek adımlı ipucu dizisi `Durum.tekAdim`da bir kez kurulur) **`EsyaUyar` her sürükleme karesinde `string[]` tahsis ediyor (`BolumYoneticisi.AgirCekim.cs:288-293`):**
  - `SurukleEsya.CocugaCek` → `YereKonmaliVerilmemeli` / `BeklenenYuvaIsinda` → `beklenen.Split('|')` eşya sürüklenirken her kare çağrılıyor. `IndexOf('|')` ile sıfır-GC indeks karşılaştırmasına çevrilmeli.
- ✅ (paket 2: yerleşik Quad ağı paylaşılır, çarpıştırıcı hiç eklenmez) **`SurukleEsya.IzKur()` primitif + `DestroyImmediate` (`SurukleEsya.cs:122-132`):**
  - Her sürüklenir eşya `Awake()`'inde `GameObject.CreatePrimitive(PrimitiveType.Quad)` + `DestroyImmediate(Collider)` çağırıyor. Paylaşımlı tek bir `Quad` mesh referansıyla `new GameObject(..., typeof(MeshFilter), typeof(MeshRenderer))` yapılmalı.
- ✅ (paket 2: `Parca.CanliBoya`) **`RobotSupurge.cs` malzeme klonlaması (`RobotSupurge.cs:41, 211`):**
  - `isik.material.color = ...` çalışma zamanında `Material` klonu üretip sızdırıyor → `Parca.CanliBoya` (`MaterialPropertyBlock`) kullanılmalı.
- **Sınırsız büyüyen statik önbellekler:**
  - ✅ (paket 2: `Parca.OnbellekTemizle`, bölüm kurulumunda asıl malzemesi yok olan renk eşleri yok edilir) `Parca.cs` (satır 43–67): `varyantlar` sözlüğü `new Material(esas)` kopyalarını oturum boyunca tutuyor; Addressables paketleri bırakılınca eski `esas` referansları birikebilir.
  - ✅ (paket 2: `Saydamlastirici.OnbellekTemizle`) `Saydamlastirici.cs` (satır 96–107): `ekler` sözlüğü `new Material(m)` saydam kopyalarını hiç `Destroy` etmiyor.
  - ✅ (paket 2: kutu ağı sayı anahtarlı (tahsissiz), önbellek 256 ağı aşınca bölüm kurulumunda kullanılmayan ağlar yok edilir — `MeshUretici.Temizle`) `MeshUretici.cs` (satır 13–29): `onbellek` sözlüğü `HideFlags.DontSave` mesh'lerini oturum boyunca saklıyor ve `$"kutu_{...}"` string anahtarı tahsis ediyor → `ValueTuple` anahtarı + bellek sınırı / dünya geçişinde temizlik eklenmeli.
- **`Resources.UnloadUnusedAssets()` eksikliği:** Yalnız `StudyoAcilisi` ve Meta-Ev çıkışında çağrılıyor; `Kartpostal`, `Popup`, `CocukIzi` gibi `Resources.Load` kullanımlarından sonra uzun oturumlarda temizlenmiyor.
- ✅ (paket 1 commit'inde: sürüm derlemesinde `Debug.unityLogger.filterLogType = Warning` + Log yığın izi yok; editör ve geliştirici derlemesi etkilenmez) **39 çalışma zamanı `Debug.Log`:** Release build'de string birleştirme + stack trace maliyeti üretir; `[Conditional("UNITY_EDITOR")]` sarmalayıcısı veya `Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None)` eklenmeli.

---

## 6. Öncelik 2 — Varlıklar, VRAM / RAM ve APK/IPA Boyutu

### 6.1. Dokular (VRAM'de en kolay %50–70 tasarruf)
- ✅ (paket 3, 2026-12-21: doğrulandı — Android varsayılanı ASTC (PlayerSettings), iOS da ASTC; geçersiz kılma olmayan dokuların otomatik biçimi iki platformda ASTC 6x6) **Android/iOS platform override eksik:** `Assets/_Oyun` içindeki **271 dokunun 0'ında** açık `ASTC` (`6x6` / `4x4`) platform ayarı tanımlı.
- ✅ (paket 3: yalnız arayüzde kullanılan Kose, Puantiye, Yama_* dokularında mip kapandı. Balon ve Halka 3B dünyada da çizildiği (çocuğun balonu, yuva işareti SpriteRenderer) için mip açık kaldı; Simgeler kaynak dokuları oyuna atlas üzerinden girer, atlas da çocuğun 3B düşünce balonunu çizdiği için mip açık kaldı) **89 UI dokusunda `enableMipMap: 1` açık:** `Arayuz/Doku/` ve `Simgeler/` altındaki 2B UI dokularında mipmap hem **+%33 boşa VRAM** harcar hem bulanıklık yapar → kapatılmalı.
- ✅ (paket 3: Android/iOS'ta bu dokular zaten ASTC 4x4 geçersiz kılmalıydı; varsayılan platform da sıkıştırıldı. Ikon_* yalnız uygulama simgesi kaynağı, oyunda yüklenmez) **15 arayüz dokusu sıkıştırmasız (`textureCompression: 0`):** `Kece.png`, `Dikis.png`, `Golge.png`, `Balon.png`, `Halka.png`, `Kose.png`, `Puantiye.png`, `Yama_*.png`, `Ikon_1024.png` (1,94 MB), `Ikon_Arka.png` (1,08 MB), `Ikon_On.png`. Mağaza ikonlarının build'e girmediği doğrulanmalı; UI dokularına `ASTC 4x4/6x6` uygulanmalı.
- ✅ (paket 3: doğrulandı — kaynağı 1024'ten büyük her dokunun mobildeki etkin sınırı zaten 1024; halılar Android/iOS'ta 1024 ASTC 6x6, görüntü aynı) **30 büyük doku `maxTextureSize >= 2048`:** `HaliDesen_Oval.png` (1,87 MB), `HaliDesen_Kare.png` (1,85 MB), `Plaj_Arka.png`, `Veranda_Arka.png`, `Balkon_Arka.png`, `Bahce_Arka.png`, `Tablo_Salon.png`, `Pencere_*.png`, `Cocuk_lambert10_BASE_COLOR.png`. Dikey mobil ekranda (`renderScale: 0.8`) bunların `1024` (tablo/pencere süslerinde `512`) yapılması VRAM'i 4× azaltır.
- **UI Sprite Atlası:** Şu an yalnızca `Simgeler_Atlas.spriteatlasv2` var; `Arayuz/Doku/` altındaki ana UI dokularının ikinci bir `UI_Ana_Atlas`'ta toplanması UI batch/draw call sayısını düşürür.

### 6.2. 3B Modeller, `CocukIzMesh.asset` ve Çok Parçalı Prefablar
- ✅ (paket 3: Unity ağ LOD üreticisiyle ten+giysi sadeleşti, saç kartları tam kaldı (sadeleşince saçta delik açılıyordu), tepeler 4 mm şişirildi; renk 8 bit, uv3 16 bit. 13.108 → 6.409 üçgen, 14.233 → 5.625 tepe, dosya 2,75 → 0,93 MB; un/çamur/ruj/su/pudra izleri önce/sonra aynı) **`Resources/Karakter/CocukIzMesh.asset` (`2,62 MB`):** `14.233 vertex`, `39.324 index` (**13.108 üçgen**). Tek bir kaza izi mesh'i için aşırı yoğun; ~1.500–2.500 üçgene sadeleştirilmesi (~6× tasarruf) önerilir.
- **FBX import ayarları (309 model):**
  - `306/309` modelde `meshCompression: Off (0)` → `Medium` açılmalı.
  - ✅ (paket 3: 213 FBX'te kamera/ışık/blendshape içe aktarma kapandı; hiçbir FBX'te kamera, ışık ya da blendshape yoktu, çıktı aynı) `212/309` modelde `importBlendShapes: 1`, `195/309` modelde `importCameras/Lights: 1` → gereksiz olanlarda kapatılmalı.
  - ❌ (paket 3: değiştirilmedi — 50 okunur modelin hepsi çalışma zamanı statik birleştirmesinde (OdaBirlestir: SekilDekor/OdaSekil, Evim: MetaEv ve KayKit mobilya, plaj avlusu D3 süsleri) okunuyor; okunmaz olursa birleşmez) `50/309` modelde `isReadable: 1` (RAM'de CPU+GPU çift kopya). `StaticBatchingUtility.Combine` kapsamına girmeyen (hareketli eşya/dekor) modellerde `isReadable: 0` yapılmalı.
  - Büyük karakter/animasyon FBX'leri (`KediOreo.fbx` 3,47 MB, `Anne@Kizgin.fbx` 1,61 MB, `Cocuk.fbx` 1,28 MB, `Cocuk@*.fbx` 0,7–1,1 MB): Animasyon FBX'lerinde mesh tekrarının kapalı olduğu ve `Animation Compression = Optimal` kullanıldığı doğrulanmalı.
- **Ağır oda ve eşya prefabları:**
  - `Bahce*.prefab`: **335–356 GO / 303–321 `MeshRenderer`** · `Balkon`: `211 MR` · `PlajAvlu`: `202 MR` · `Veranda*`: `173–183 MR` · `BoyaIzleri.prefab`: `132 MR` · `PapatyaDemeti.prefab`: `51 MR`.
  - Çok parçalı süslerin (`BoyaIzleri`, `PapatyaDemeti`, bahçe çit/çalı kümeleri) tek birleşik mesh olarak dışa aktarılması `Instantiate` süresini ve draw call'ı belirgin düşürür.
  - ✅ (paket 3: oda kurulumunda 30 cm altı durağan süslerin gölgesi artık her kademede kapanır (önce yalnız Düşük); oda şekli dekoru da dahil) Toplam `1.413` `CastShadows=On` renderer'dan zemin/halı ve 30 cm altı küçük süslerde gölgeyi prefab seviyesinde kapatmak (yalnız `Dusuk` kademede değil) tüm cihazlarda shadow pass maliyetini hafifletir. Ayrıca `51/104` malzemede `GPU Instancing` kapalı (`Enable GPU Instancing` açılmalı). ✅ (paket 3: URP/Lit malzemelerde açıldı — SRP Batcher dışında kalan MaterialPropertyBlock'lu çizimler örneklenir, Lit'in örnekleme çeşitlemesi zaten derlemedeydi; çalışma kopyasında ilgisiz değişikliği olan 15 malzemeye dokunulmadı; Unlit/Particles'a yeni çeşitleme eklememek için açılmadı)

### 6.3. `Resources/` (`20,08 MB`), Sesler, Fontlar ve Kullanılmayan Paketler
- ✅ (paket 3: `Assets/_Oyun/Kartpostal`, Addressables grubu "Kartpostal" (her kare ayrı paket), `Yaramaz/Entegrasyon/Kartpostal paketini kur`; gösterilirken yüklenir, kapanınca bırakılır) **`Resources/Kartpostal` (`4,53 MB`, 12 dosya):** Yalnız nadir gösterilen kartpostallar; `Addressables`'a taşınmalı veya gösterim sonrası `Resources.UnloadAsset` çağrılmalı.
- ✅ (paket 3: doğrulandı — 3B çalınan bütün klipler zaten mono; stereo kalan yalnız 2 müzik) **Sesler (`61/119` klip stereo / `forceToMono: 0`):** 3B dünya efektleri (`Fiskiye`, `SacKurutma`, `RobotSupurge`, `Camur`, `SuSicrama`, `Konfeti` vb.) `Force To Mono` yapılmalı (hem ses RAM'i yarıya iner hem 3B yönlendirme iyileşir).
- **Fontlar (`~15,6 MB` temel paket):**
  - `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF` (`2,80 MB`) oyunda kullanılmıyorsa `TMP Settings` varsayılanından çıkarılıp kaldırılabilir.
  - `Baloo_SDF.asset` (`6,74 MB`) ve `BalooOrta_SDF.asset` (`6,07 MB`) atlas boyutu/karakter seti yalnızca desteklenen Latin+TR/DE/FR/ES/PT/ID gliflerine daraltılırsa ~6–8 MB RAM ve paket boyutu kazanılır.
- **Kullanılmayan paketler ve Build ayarları (`Packages/manifest.json` & `ProjectSettings.asset`):**
  - ✅ (paket 5: kodda, asmdef'te, sahne/prefabda ve paket bağımlılıklarında kullanılmadığı doğrulanıp kaldırıldı: visualscripting, timeline, multiplayer.center, modüller director (yalnız timeline istiyordu), terrainphysics, tilemap, cloth, vehicles, vr, xr, wind, video. Kalan: `physics2d` — MCP for Unity aracı istiyor; `terrain` — URP çekirdeği istiyor. Kod ayıklama düzeyi değişmedi) Kullanılmıyorsa `com.unity.visualscripting`, `com.unity.timeline`, `com.unity.multiplayer.center` ve kullanılmayan dahili modüller (`physics2d`, `terrain`, `tilemap`, `cloth`, `vehicles`, `vr`, `xr`, `wind`, `video`) kaldırılabilir.
  - `managedStrippingLevel`: Android/iOS'ta `Low (1)` → `Medium (2)` (gerekli tipler `link.xml` ile korunarak) APK/IPA boyutunu ve IL2CPP derleme süresini azaltır.

- ✅ **Gölgelendirici ısıtma (paket 2):** `ShaderIsitma` yükleme örtüsü altında `Resources/Performans/ShaderIsitma.shadervariants` listesini kare kare ısıtır; liste editörde `Yaramaz/Performans` menüsüyle (Mobile kalite, 1–120 regresyon) kaydedilir.

---

## 7. Önerilen Uygulama Sırası (Etki / Efor)

1. **Hızlı GPU kazanımı (~30 dk):** `SampleSceneProfile` 6-iterasyon HQ Bloom'u kapat/hafiflet + `Mobile_RPAsset` kullanılmayan özellikleri kapat (`StoreActions = Discard`) + FXAA/MSAA çakışmasını düzelt + `Performans.Izleyici`'yi tüm kademelerde aç.
2. **Hızlı UI & açılış kazanımı (~1–2 saat):** `Kece.cs` `OnEnable` yeniden kurulumunu ve 855 gereksiz `raycastTarget`'ı düzelt + salt görsel Canvas'lardaki `GraphicRaycaster`'ları temizle + `Dil.cs` tek sütun akışlı CSV okuma.
3. **Seviye yükleme hızlandırma (~2 saat):** `YolHaritasiKur()` sınırını `odaSiniri`'na daralt (aynı bölüm tekrarında atla) + `BaslangicSec()` sonuçlarını editörde `BolumVerisi`'ne fırınla + `EsyaUyar` sıfır-GC + `SurukleEsya` paylaşımlı Quad + `RobotSupurge` `MaterialPropertyBlock`.
4. **VRAM & Build boyutu (~2–3 saat):** 271 dokuya Android/iOS `ASTC` ayarı, 89 UI dokusunda mipmap kapatma, 30 büyük dokuda `maxTextureSize` 1024/512, `UI_Ana_Atlas`, `CocukIzMesh` sadeleştirme, FBX `meshCompression`/`isReadable` temizliği, 3B seslerde `Force To Mono`, `Kartpostal` → Addressables.
5. **Büyük mimari kazanç (~3–4 saat):** `HaritaEkrani` 4.885 nesnesini `Oyun_EvKamerasi.unity`'den ayırıp Addressables prefabına veya virtualized scroll'a taşı + `DynamicsManager` katman matrisi + `Prebake Collision Meshes` + kullanılmayan Unity modüllerinin kaldırılması.
