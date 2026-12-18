# Oda Şekilleri (A / B / C / D) ve 3 Katmanlı "Yaşayan Ev" Yerleşim Sistemi

> **Amaç:** Hem 1–40+ bölümlerdeki odaların birbirinin kopyası olmaktan çıkıp "farklı evlerin odaları" gibi hissettirmesi, hem de **Meta Ev (Evim)** ekranında oyuncunun **yıldızla oda kat planı (şekli)** açabilmesi için ortak mimari, kamera ve simetri standardı.  
> **Görsel Prototipler:** `Araclar/Blender/oda_sekilleri/onizleme/tum_odalar_abcd.html` *(tüm 6 oda × 4 şekil = 24 kat planı)* · `salon_abcd.html`

---

## 1. Altın Kör Nokta ve Kamera Kuralları (KESİN UYULUR)

Oyunun ana kamerası (`KAM 1`) daima **sol-ön tavan köşesinde (`-X, -Z, +Y`)** konumlanır ve çaprazdan **arka-sağ köşeye (`+X, +Z`)** bakar.

1. **Tek Kamera (`KAM 1`) İçin %0 Kör Nokta Kuralı:**
   - Oda şeklindeki her iç basamak veya girinti yüzeyi **doğrudan `KAM 1`'e dönük** olmalıdır.
   - **Doğru L-Tipi:** Basamak **arka-sağ köşede (`+X, +Z`)** olur → içeri giren iki duvar da kameraya bakar, **%0 kör nokta**.
   - **Yasak L-Tipi (tek kamerada):** Basamak *arka-solda (`-X, +Z`)* olursa ön duvar arka tarafı kapatır ve kör cep doğurur.
   - **Doğru Cumba:** Yan duvarlar dik değil **45° açılı trapez** yapılır → kameranın çapraz ışını cumbanın iki ucunu da görür, **%0 kör nokta**.
2. **`KAM 2` Zorunluluk Kuralı:**
   - İleride bir odaya ön/yan taraftan çıkıntı yapan bölme duvarı veya gizli arka cep (*Tip E — İki Bölmeli*) eklenirse **otomatik olarak `KAM 2` (`KameraDegistirici`)** zorunludur; kör noktada asla etkileşimli eşya bırakılmaz.
3. **Etkileşimli Duvar Kuralı:**
   - Priz, duvar rafı, tablo, kapı ve saat yalnız `KAM 1`'in doğrudan gördüğü duvarlara (`+Z` arka, `+X` sağ, arka-sağ L basamağı veya 45° kesik duvar) konur.

---

## 2. Dört Standart Oda Şekli (A / B / C / D) ve Meta Ev Yıldız Ekonomisi

| Tip | Ad | Mimari Özellik | Kör Nokta | Meta Ev Fiyatı | `EvOdasi.sekil` Izgara Maskesi (Örnek 6×6) |
|---|---|---|---:|---:|---|
| **Tip A** | **Klasik Kare** | `5,0 × 5,0 m` standart kare oda | %0 (1 Kam) | **Ücretsiz** | `######` × 6 |
| **Tip B** | **L-Tipi Köşeli** | Arka-sağ köşe basamaklı L plan | %0 (1 Kam) | **10 ★** | Üst 2 satır `####..`, alt 4 satır `######` |
| **Tip C** | **Cumbalı Geniş** | Arka duvarda 45° trapez cumba + pencere sediri | %0 (1 Kam) | **15 ★** | Üst 1 satır `.####.`, alt 5 satır `######` |
| **Tip D** | **45° Köşe Kesik** | Arka-sağ 45° kesik, kameraya dik panoramik pencere | %0 (1 Kam) | **20 ★** | Üst-sağ köşe diyagonal kesik |

---

## 3. 3 Katmanlı "Yaşayan Ev" ve Simetri Yerleşim Sistemi (1–40+ Standart)

Odaların "bomboş kutu" gibi durmaması, aynı zamanda bulmacanın okunurluğunu ve mobil FPS'i bozmaması için her oda **3 katmanla** döşenir:

### Katman 1 — Simetrik Çapa Mobilyalar (Seçenek A: `5,0 × 5,0 m` Tam Yaşam Alanı — Kullanıcı Kararı 2026-12-17)
- **Oda Ölçeği Korunur (`5,0 × 5,0 m`):** Mevcut 40 bölümün `odaSiniri` değişmez; boşluk hissi **tam yaşam alanı gruplamasıyla** giderilir:
  - **Tam Oturma Grubu:** Geniş 3'lü kanepe (`2,0 m`) + 90° dönük **tekli berjer** + **büyük çift katmanlı halı** (`2,85 × 2,20 m`) + orta sehpa.
  - **Yan Duvar Yaşam Hattı:** TV ünitesi / konsol + TV + **3'lü tablo galerisi** (veya kitaplık + saat).
  - **Ön-Sol Alçak Çocuk Oyun Köşesi (`< 42 cm`):** Yuvarlak örgü halı + oyuncak sandığı + ahşap tren + örgü puf *(alçak olduğu için `KAM 1`'i kesinlikle kapatmaz!)*.
- **Merkez Eksen Simetrisi:** `Pencere → Kanepe/Yatak/Tezgâh → Halı → Sehpa/Masa` aynı merkez ekseninde hizalanır.
- **Sıfır Rastgele Açı:** Duvara yaslı her mobilya duvar normaline **tam dik (`0° / 90° / -90° / -45°`)** ve duvardan sabit **`5–8 cm`** payla oturur.

### Katman 2 — "Yaşayan Ev" Statik Süs & Lambri Katmanı (0 FPS Kaybı)
- **Duvar Doluluğu:** Alt yarı **ahşap lambri (`0–1,02 m`) + üst çıta + süpürgelik**, uzun kornişli perde, **3'lü tablo galerisi**, `Dekor_DuvarSaati`, `Dekor_DuvarRafi`.
- **Köşe Cepleri (yolu kapatmaz):** `Dekor_SaksiMonstera`, `Dekor_Lambader`, `Dekor_SaksiKaktus`, `Dekor_Puf`, `Dekor_OyuncakSandigi`, `Dekor_KitaplikMini` (`Araclar/Blender/meta_ev_dekor/`).
- **Performans:** Bu katmandaki tüm süsler çarpışmasız ve `StaticBatching` ile tek çizim çağrısında birleştirilir.

### Katman 3 — Bulmaca Görsel Hiyerarşisi
- **Süs eşyaları** yumuşak/pastel tonda ve hareketsizdir.
- **Etkileşimli bulmaca eşyaları** (vazo, kedi, priz kapağı, oyuncak…) daha canlı ve doygun renkte öne çıkar (`GDD.md` §2).

---

## 4. Her Odaya Özgü 4 Mimari Şekil (6 Oda × 4 = 24 Özgün Kat Planı)

> **Kullanıcı Kararı (2026-12-17):** Aynı A/B/C/D kalıbı her odaya kopyalanmaz; her oda kendi işlevine özgü 4 farklı mimari şekle sahiptir (%0 kör nokta · `KAM 1` doğrulamalı; Meta Ev'de A ücretsiz, B=10★, C=15★, D=20★).

| Oda (40 Bölüm) | Tip A (Ücretsiz) | Tip B (10 ★) | Tip C (15 ★) | Tip D (20 ★) |
|---|---|---|---|---|
| **Salon (10)** | Klasik Kare (`Bolum01`, `Bolum02`, `Sv02`) | Arka-Sağ L-Tipi (`Bolum08`, `Sv18`, `Yn30_Izler`) | 45° Trapez Cumbalı (`Sv23`, `Yp15_Deliller`) | 45° Köşe Kesik Panoramik (`Sv38`, `Yp36_Baba`) |
| **Mutfak (7)** | Klasik L-Tezgâhlı Kare | Ada Tezgâhlı Geniş (`5,6×4,8 m`) | Açık Kiler Nişli | Uzun Galeri & Kahvaltı Barı (`6,0×3,8 m`) |
| **Çocuk Odası (7)** | Klasik Kare | Çadır / Oyun Köşeli L-Oda (`D2_KampCadir`) | Cumbalı Okuma & Çizim Odası | 45° Panoramik & Ranza Köşeli (`D3_Ranza`) |
| **Koridor / Antre (7)** | Dar-Uzun Klasik Koridor (`6,2×3,4 m`) | Merdiven Sahanlıklı Antre | Sekizgen Geniş Giriş Fuayesi | Açık Ahşap Kemerli Koridor |
| **Banyo (5)** | Klasik Kare | Yükseltilmiş Spa Platformlu (+20 cm) | Şeffaf Cam Duşakabinli Uzun (`5,6×3,8 m`) | Çamaşır Nişli Banyo |
| **Bahçe (4)** | Klasik Çitli Çim Bahçe | Ahşap Pergolalı / Çardaklı | Taş Teraslı & Mini Havuzlu | Taş Patikalı & Sebze Tarhlı |

---

## 7. 3B Yapı & Mobilya Entegrasyon Kuralları (`Araclar/Blender/oda_yapilari/`)

> **Kullanıcı Kararı — Primitif Mobilya Yasağı (2026-12-17):** **Oyunda artık hiçbir mobilya Unity küp/silindir primitif prefabı olarak kullanılmayacaktır.** Tüm mobilyalar Blender'da üretilen ayrı parçalı, mobil optimize FBX modellerle kurulur. `Araclar/Blender/oda_yapilari/` (18 FBX) ve `Araclar/Blender/mobilya_yenileme/` (13 FBX) paketleri oyuna entegre edilirken aşağıdaki kurallar zorunludur:

### 7.1. Eski Primitif Prefabların Yenilerle Değiştirilmesi
`Assets/_Oyun/Prefablar/Mobilya/` içindeki küp/primitif tabanlı tüm eski mobilya prefabları çıkarılacak ve yerlerine yeni FBX modeller bağlanacaktır (collider ve mevcut etkileşim scriptleri korunarak görsel mesh değiştirilir):

| Eski Primitif Prefab (`Prefablar/Mobilya/`) | Yeni FBX Modeli |
|---|---|
| `Televizyon.prefab` | `oda_yapilari/Yapi_TVUnitesi.fbx` |
| `Koltuk.prefab` | `oda_yapilari/Yapi_TekliBerjer.fbx` |
| `KrdPortmanto.prefab` | `oda_yapilari/Yapi_Portmanto.fbx` |
| `Yatak.prefab` | `oda_yapilari/Yapi_CocukYatagi.fbx` |
| `KrdKonsol.prefab` | `oda_yapilari/Yapi_DresuarAyna.fbx` |
| `MtfTezgahCekmeceli` + `MtfTezgahKilitli` + `MtfOcak` | `oda_yapilari/Yapi_MutfakTezgahSeti.fbx` |
| `Lavabo.prefab` + `AynaDolabi.prefab` | `oda_yapilari/Yapi_BanyoLavaboSeti.fbx` |
| `MtfBuzdolabi.prefab` | `oda_yapilari/Yapi_BuzdolabiRetro.fbx` |
| `Kanepe.prefab` | `mobilya_yenileme/Mob_Kanepe.fbx` |
| `Kitaplik.prefab` | `mobilya_yenileme/Mob_Kitaplik.fbx` |
| `KediKulesi.prefab` | `mobilya_yenileme/Mob_KediKulesi.fbx` |
| `Masa.prefab` | `mobilya_yenileme/Mob_YemekMasasi.fbx` |
| `Sandalye.prefab` | `mobilya_yenileme/Mob_Sandalye.fbx` |
| `Gardirop.prefab` | `mobilya_yenileme/Mob_Gardirop.fbx` |
| `CekmeceliDolap.prefab` / `Dolap.prefab` | `mobilya_yenileme/Mob_CekmeceliDolap.fbx` |
| `Klozet.prefab` | `mobilya_yenileme/Mob_Klozet.fbx` |
| `Kuvet.prefab` | `mobilya_yenileme/Mob_KlasikKuvet.fbx` |
| `BahceBanki.prefab` | `mobilya_yenileme/Mob_BahceBanki.fbx` |
| `BahceKumHavuzu.prefab` | `mobilya_yenileme/Mob_BahceKumHavuzu.fbx` |
| `B5_OyuncakSandigi.prefab` | `mobilya_yenileme/Mob_OyuncakSandigi.fbx` |
| `KrdAyakkabilik.prefab` | `mobilya_yenileme/Mob_Ayakkabilik.fbx` |

Diğer 10 model (`#1–8`, `#12`, `#14`) oyunda ilk kez eklenecek yeni mimari/mobilya yapılarıdır.

### 7.2. Tüm Oyun Eşyalarında Doku, Malzeme ve Renk Bütünlüğü
Oyuna entegrasyon sırasında **eski kalan tüm eşyalar + yeni oda yapıları (`oda_yapilari`) + Dünya 2/3 (`dunya2`, `dunya3`) + Meta Ev (`meta_ev`, `meta_ev_dekor`) + Kaza İzleri (`kaza_izi`)** tek bir ortak görsel dilde birleştirilmelidir:
- **Ortak Shader & Malzeme Ailesi:** Tüm mobilya ve eşyalar aynı URP/Lit (veya oyunun ortak mat-keçe/pastel) materyal şablonunu kullanmalıdır; bir mobilya aşırı parlak, diğeri tamamen düz/mat kalmamalıdır.
- **Yüzey Pürüzlülüğü (Smoothness/Roughness) Uyumu:**
  - *Keçe / Kumaş / Yorgan / Minder:* Yüksek pürüzlülük (mat, yumuşak geçişli — `roughness ~0.85–0.95`).
  - *Ahşap / Parke / Mobilya:* Sıcak meşe/ceviz/bal tonlarında yarı mat (`roughness ~0.68–0.80`).
  - *Seramik / Porselen / Mermer / Retro Buzdolabı:* Hafif cilalı (`roughness ~0.18–0.28`), aşırı ayna parlaması yok.
  - *Pirinç / Krom / Kulp / Musluk:* Sıcak altın veya yumuşak krom (`metallic ~0.80–0.90`, `roughness ~0.20–0.30`).
- **Renk Paleti Uyumu:** Oyunun sıcak toprak + pastel keçe paletine (krem, sıcak ahşap, adaçayı/turkuaz/mint, mercan, hardal, yumuşak kiremit) uymayan neon, aşırı doygun veya soğuk gri eski prefab materyalleri entegrasyon sırasında bu palete çekilmelidir.
- **Doku ve Ölçek Kontrolü:** Aynı odadaki eski ve yeni eşyalar yan yana konduğunda (ör. mevcut `Kanepe` ile yeni `Yapi_TekliBerjer` ve `Yapi_TVUnitesi`) ahşap tonu, oturma yüksekliği ve keçe/kumaş dokusu mutlaka yan yana test edilip eşitlenmelidir.
- **Kaldırılabilir Hafif Eşya Ayrımı Kuralı (Kullanıcı Kararı 2026-12-17):** Oyunda ağır olmayan her eşya parmakla kaldırılabildiği (altına anahtar/ipucu saklanabildiği) için mobilya üzerindeki **hiçbir hafif eşya (kırlent, yastık, kesme tahtası, kova, kürek, ütü, can simidi, saklama kutusu vb.) mobilya gövdesine birleşik/kaynaklı olamaz.** Bu parçalar FBX içinde mutlaka ayrı, bağımsız alt nesne (child mesh) olarak ayrılır; entegrasyonda gerekirse kaldırılıp altına eşya saklanabilmesi için ayrı `SurukleEsya` olarak bağlanır veya mobilyadan çıkarılıp ayrı prefab yerleştirilir.
