# Oda Şekilleri — 21 Özgün Yapı & Mobilya 3B Paketi (`Yapi_*.fbx`)

`Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md` içindeki 24 oda kat planında ve eski primitif mobilyaların yerine kullanılan yapısal/büyük mobilya parçalarıdır (`uret_yapilar.py`, `uret_yapilar_ek.py`, `uret_acilir_revize.py`).

- **Tüm 21 Model Galerisi:** `onizleme/galeri.html`
- **14 Açılır (Kapalı + Açık) Karşılaştırma Galerisi:** `onizleme_acilir/galeri.html`

| # | Dosya | Açılır Parçalar (`Acilir.cs` Uyumlu) | Üçgen | Hedef Oda / Prefab |
|---:|---|---|---:|---|
| 1 | `Yapi_AhsapMerdiven.fbx` | — *(3 parça)* | 912 | Koridor K-B |
| 2 | `Yapi_PergolaCardak.fbx` | — *(6 parça)* | 2.652 | Bahçe Bh-B |
| 3 | `Yapi_MutfakAdasi.fbx` | `Cekmece_1..3` + `Kapak_1..3` *(içi oyuk)* | 3.804 | Mutfak M-B |
| 4 | `Yapi_KahvaltiBari.fbx` | — *(4 parça)* | 1.036 | Mutfak M-D |
| 5 | `Yapi_SebzeTarhi.fbx` | — *(6 parça)* | 2.700 | Bahçe Bh-D |
| 6 | `Yapi_BahceHavuzu.fbx` | — *(3 parça)* | 724 | Bahçe Bh-C |
| 7 | `Yapi_CamDusKabin.fbx` | — *(3 parça)* | 232 | Banyo Bn-C |
| 8 | `Yapi_SpaKuvetPlatform.fbx` | — *(4 parça)* | 416 | Banyo Bn-B |
| 9 | `Yapi_TVUnitesi.fbx` | `Cekmece_Sol`, `Cekmece_Sag` *(3B içi oyuk + 2 açık raf)* | 1.848 | `Televizyon.prefab` / Salon A/B/D |
| 10 | `Yapi_TekliBerjer.fbx` | — *(3 parça)* | 656 | `Koltuk.prefab` / Salon A/B/C/D |
| 11 | `Yapi_Portmanto.fbx` | — *(3 parça)* | 720 | `KrdPortmanto.prefab` / Koridor |
| 12 | `Yapi_BahceMasaSeti.fbx` | — *(3 parça)* | 988 | Bahçe A/B/C |
| 13 | `Yapi_CocukYatagi.fbx` | — *(4 parça)* | 840 | `Yatak.prefab` / Çocuk Odası |
| 14 | `Yapi_CalismaMasasi.fbx` | `Cekmece_1..3` *(3B içi oyuk + ayrı `Sandalye`)* | 2.540 | Çocuk Odası Ç-A/B/C/D |
| 15 | `Yapi_DresuarAyna.fbx` | `Cekmece_Sol`, `Cekmece_Sag` *(3B içi oyuk)* | 2.184 | `KrdKonsol.prefab` / Koridor |
| 16 | `Yapi_MutfakTezgahSeti.fbx` | `Cekmece_1..4` + `Kapak_Alt_1..4` + `Kapak_Ust_1..4` | 4.568 | Mutfak M-A/B/C/D |
| 17 | `Yapi_BanyoLavaboSeti.fbx` | `Kapak_Sol`, `Kapak_Sag` + `AynaDolabi_Kapak` | 1.788 | `Lavabo.prefab` / Banyo |
| 18 | `Yapi_BuzdolabiRetro.fbx` | `Kapak_Ust`, `Kapak_Alt` *(sağ menteşe + 4 iç raf)* | 1.032 | `MtfBuzdolabi.prefab` / Mutfak |
| 19 | `Yapi_MutfakTezgahTekil.fbx` | `Cekmece_1..3` + `Kapak_Sol`, `Kapak_Sag` *(yeni 1-1)* | 2.472 | `MtfTezgahCekmeceli` / `MtfTezgahKilitli` |
| 20 | `Yapi_MutfakOcakFirin.fbx` | `FirinKapak` *(alt menteşe)* + `Dugme_0..3` *(yeni 1-1)* | 1.556 | `MtfOcak.prefab` |
| 21 | `Yapi_AynaDolabi.fbx` | `Kapak` *(sol menteşe, ayna + kulp child, 2 iç raf)* | 668 | `AynaDolabi.prefab` |
| 22 | `Yapi_DuvarPortmanto.fbx` | `Tahta`, `Kancalar`, `Mont`, `Semsiye` *(1-1 duvar paneli, `~0.98×0.86 m`)* | 2.068 | `KrdPortmanto.prefab` |

## Unity `Acilir.cs` Entegrasyon Notları (2026-12-18)

1. **Menteşe Pivotları & Hiyerarşi:** Tüm kapakların (`Kapak_*`, `FirinKapak`, `Kapak`) yerel pivotu doğrudan menteşe eksenindedir (`bake_space_transform=False` ile korundu). Kulplar (`*_Kulp`), aynalar (`*_Ayna`, `AynaDolabi_Cam`) ve fırın camı (`FirinKapak_Cam`) kapağın `child` nesnesidir; kapağa `Acilir (Tur.Kapak)` bağlandığında hepsi birlikte döner.
2. **3B İçi Oyuk Çekmeceler:** Her `Cekmece_*` nesnesinin altında 3B içi oyuk çekmece kutusu (`*_IcKutu`) ve kulp (`*_Kulp`) bulunur; `Acilir (Tur.Cekmece)` ile yerel `-Z` ekseninde öne kaydırılır, içine `Yuva` ile anahtar/eşya yerleştirilebilir.
3. **Eski Primitif Prefab Değişimi:** Oyundaki mevcut eski primitif prefablar (`Televizyon`, `Koltuk`, `KrdPortmanto`, `Yatak`, `KrdKonsol`, `MtfTezgah*`, `MtfOcak`, `Lavabo`, `AynaDolabi`, `MtfBuzdolabi`) yerlerine birebir karşılık gelen FBX modelleri takılarak yenilenir.
4. **Doku & Malzeme Bütünlüğü:** Entegrasyon sırasında tüm eski ve yeni eşyalar aynı ortak sıcak pastel-keçe renk paleti ve matlık/parlaklık değerleriyle birleştirilir (`Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md` §7.2).
