# Çocuk Kaza İzi — 3B Aksesuar Modelleri (2026-12-17)

Tüm modeller Blender 5.3 ile `Araclar/Blender/cocuk/Cocuk_kaynak.blend` (boy 1,05 m, Humanoid iskelet) üzerinde ölçülendirilip 4 açıdan (ön, sağ, sol, çapraz) kontrol edilerek dışa aktarıldı.

- **Üretim betiği:** `Araclar/Blender/kaza_izi/uret.py`
- **4 açılı önizlemeler:** `Araclar/Blender/kaza_izi/onizleme/` (`galeri.html` ile tek sayfada incelenebilir)
- **Pivot kuralı:** Her FBX'in `(0, 0, 0)` noktası aşağıdaki hedef kemiğin baş konumuna ayarlıdır; Unity'de ilgili `HumanBodyBones` kemiğine yerel sıfır konumla (`localPosition = Vector3.zero`) bağlanır.

| # | FBX Dosyası | Hedef Kemik | Kullanım / Seviyeler |
|---|---|---|---|
| 1a | `Kaza_TK_Sargi.fbx` | `Spine2` (Chest) | Sv38 Tuvalet kâğıdı rulosu (gövde/omuz sargısı) |
| 1b | `Kaza_TK_Rulo.fbx` | `RightHand` | Sv38 Boş karton rulo + son yırtık kâğıt |
| 2a | `Kaza_Kopuk_BasTaci.fbx` | `Head` | Sv5, Sv6, Sv10, Sv19 Köpük tacı + burun baloncuğu |
| 2b | `Kaza_Kopuk_Omuz.fbx` | `Spine3` (UpperChest) | Köpük omuz öbekleri |
| 3 | `Kaza_Abajur_Sapka.fbx` | `Head` | Sv4 Lamba kazası (pileli abajur şapka) |
| 4 | `Kaza_Hediye_Fiyonk.fbx` | `Head` | Sv14 Hediye paketi (kırmızı fiyonk + altın kıvrık kurdele) |
| 5a | `Kaza_Kitap_Sapka.fbx` | `Head` | Sv28 Kitap yağmuru (kafada ters açık kitap) |
| 5b | `Kaza_Yildiz_Halka.fbx` | `Head` | Sv28, Sv33, Sv12 Dönen keçe yıldız halkası (Y ekseninde döndürülebilir) |
| 6 | `Kaza_Kirmizi_Corap.fbx` | `Head` | Sv21 Pembe çamaşır (kafada tek kırmızı çorap) |
| 7a | `Kaza_Tuy_Kumesi.fbx` | `Head` | Sv1, Sv33 Minder / yastık savaşı (saçta 7 keçe tüy) |
| 7b | `Kaza_Kedi_Tuyu.fbx` | `Spine3` (UpperChest) | Kedi kazaları: göğüs, omuz ve sırtta büyük kabarık kedi tüyü topakları (2026-12-21: `kedi_tuyu.py`, bind pozu) |
| 7c | `Kaza_Kedi_Tuyu_Sac.fbx` | `Head` | Kedi kazaları: saçta tüy topakları |
| 7d | `Kaza_Kedi_Tuyu_KolL.fbx` / `_KolR.fbx` | `LeftArm` / `RightArm` | Kedi kazaları: üst kollarda tüy topakları (kol kemiğiyle oynar) |
| 8 | `Kaza_Ter_Damlasi.fbx` | `Head` | Lekesiz yakalanmalar (TV, kaçış, baba uyandı — şakakta mavi ter damlası) |
| 9a | `Kaza_Krema_Yuz.fbx` | `Head` | Sv3, Sv23, Sv37, Sv40 Krema/pasta/kurabiye (yüzde & saçta krema + renkli süs) |
| 9b | `Kaza_Kurabiye_El.fbx` | `RightHand` | Sv23, Sv37, Sv40 Isırılmış çikolata parçalı kurabiye |
| 10a | `Kaza_Ruj_El.fbx` | `RightHand` | Cizim kazaları (siyah-altın kovanlı eğik uçlu ruj) |
| 10b | `Kaza_Yem_Kutu_El.fbx` | `RightHand` | Sv13, Sv20 Ters dönmüş kapağı açık yem/mama kutusu |
| 10c | `Kaza_Kirik_Parca_El.fbx` | `RightHand` | Kirilma kazaları (kulplu kırık seramik vazo parçası) |
| 11 | `Kaza_D2_BoyaKovasi_Bas.fbx` | `Head` | Dünya 2 Boya Kutusu kazaları (S46, S56F, S71 — kafada metal kova + kırmızı damlalar) |
| 12 | `Kaza_D2_PatlakSimit_Bel.fbx` | `Spine2` | Dünya 2 Pompa Patlaması (S41, S48F, S49, S62 — belde sönmüş simit) |
| 13 | `Kaza_D2_KabloDolasmis.fbx` | `Spine2` | Dünya 2 & 3 Yanlış Kablo/Fiş (S52, S60, S79, S102, S111 — 3 renkli kablo + fiş) |
| 14 | `Kaza_D2_BantSarmis_El.fbx` | `RightHand` | Dünya 2 Koli Bandı / Fermuar (S43, S54, S67, S75 — ele dolanmış koli bandı) |
| 15 | `Kaza_D3_Dondurma_Bas.fbx` | `Head` | Dünya 3 Dondurma / Pasta / Reçel (S105, S110, S117 — kafada ters külah) |
| 16 | `Kaza_D3_YosunYengec_Bas.fbx` | `Head` | Dünya 3 Plaj / Yengeç Tuzağı (S81, S83, S88F, S116 — saçta yosun + tepede yengeç) |
| 17 | `Kaza_D3_KumKovasi_Bas.fbx` | `Head` | Dünya 3 Kum Kalesi / Tepecik (S83, S94, S104F, S116 — kafada kum kovası + kum) |
| 18 | `Kaza_D3_FincanYigin_El.fbx` | `RightHand` | Dünya 3 Kule Dengesi / Çay Saati (S85, S93, S96F, S110 — elde yamuk porselen fincan) |

## Aşama 3 kalanları (2026-12-20) — `uret_asama3.py`
Unity'de `CocukIzi.BindTak` ile takılır (kök = kemik × bindpose × Euler(90,0,0)); mesh koordinatları çocuğun T pozundaki Blender koordinatlarıdır, topaklar yüzeye ışınla oturtulur.

| FBX | Kemik | Kullanım |
|---|---|---|
| `Kaza_Camur_Yuz.fbx` | `Head` | Çamur: saçta sıçrama + akıntılar, alın/yanak/çene/burunda kabarık topaklar |
| `Kaza_Camur_El.fbx` | `RightHand` | Çamur: eli ve bileği saran topaklar, parmak ucunda damla |
| `Kaza_Buhar_Bulut.fbx` | `Head` | Buhar: saçtan S kıvrımıyla yükselen yarı saydam bulut (oyunda döner) |
| `Kaza_Sigorta_Sac.fbx` | `Head` | Sigorta: kavrulmuş zikzak saç tutamları, is topakları, 3 kıvılcım |
