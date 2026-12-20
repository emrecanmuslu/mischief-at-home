# Açılır Kapaklı / Çekmeceli / İçi Oyuk Mobilyalar — 14 Revize FBX Paketi

Bu klasör, `Acilir.cs` (`Tur.Kapak` / `Tur.Cekmece`) ve iç `Yuva` sistemine tam uyumlu olacak şekilde revize edilen / eklenen **14 adet 3B FBX** modelinin toplu kopyasını içerir *(orijinalleri ayrıca `oda_yapilari/` ve `mobilya_yenileme/` içinde de günceldir)*.

- **Kapalı + Açık 4 Açılı Galeri:** `onizleme/galeri.html`

## Standartlar
- **Menteşe Pivotları:** Her kapak (`Kapak_*`, `FirinKapak`, `Kapak`) kendi menteşe kenarına pivotludur; kulp (`*_Kulp`), ayna (`*_Ayna`, `AynaDolabi_Cam`) ve fırın camı (`FirinKapak_Cam`) kapağın `child` nesnesidir (`bake_space_transform=False`).
- **3B İçi Oyuk Çekmeceler:** Her çekmece (`Cekmece_*`) altında 3B içi oyuk kutu (`*_IcKutu`) ve kulp (`*_Kulp`) bulunur; yerel `-Z` yönünde öne kayar.
- **İçi Oyuk Gövdeler:** Tüm dolap, şifonyer, gardırop, buzdolabı, fırın ve oyuncak sandığının içi oyuktur.

## İçerik (14 FBX)

| # | Dosya | Unity Prefab Karşılığı | Açılır Parçalar | Üçgen |
|---:|---|---|---|---:|
| 1 | `Yapi_TVUnitesi.fbx` | `Televizyon.prefab` | `Cekmece_Sol`, `Cekmece_Sag` + 2 açık raf | 1.848 |
| 2 | `Yapi_DresuarAyna.fbx` | `KrdKonsol.prefab` | `Cekmece_Sol`, `Cekmece_Sag` | 2.184 |
| 3 | `Yapi_MutfakTezgahSeti.fbx` | Mutfak M-A/B/C/D set | `Cekmece_1..4`, `Kapak_Alt_1..4`, `Kapak_Ust_1..4` | 4.568 |
| 4 | `Yapi_MutfakTezgahTekil.fbx` | `MtfTezgahCekmeceli` / `MtfTezgahKilitli` | `Cekmece_1..3`, `Kapak_Sol`, `Kapak_Sag` | 2.472 |
| 5 | `Yapi_MutfakOcakFirin.fbx` | `MtfOcak.prefab` | `FirinKapak` (alt menteşe), `Dugme_0..3` | 1.556 |
| 6 | `Yapi_MutfakAdasi.fbx` | Mutfak M-B adası | `Cekmece_1..3`, `Kapak_1..3` | 3.804 |
| 7 | `Yapi_BanyoLavaboSeti.fbx` | `Lavabo.prefab` | `Kapak_Sol`, `Kapak_Sag`, `AynaDolabi_Kapak` | 1.788 |
| 8 | `Yapi_AynaDolabi.fbx` | `AynaDolabi.prefab` | `Kapak` (sol menteşe + 2 iç raf) | 668 |
| 9 | `Yapi_BuzdolabiRetro.fbx` | `MtfBuzdolabi.prefab` | `Kapak_Ust`, `Kapak_Alt` (sağ menteşe + 4 iç raf) | 1.032 |
| 10 | `Yapi_CalismaMasasi.fbx` | Çocuk Odası çalışma masası | `Cekmece_1..3` + ayrı `Sandalye` | 2.540 |
| 11 | `Mob_Kitaplik.fbx` | `Kitaplik.prefab` | `Kapak_Sol`, `Kapak_Sag` (alt oyuk dolap) + 3 açık raf | 1.172 |
| 12 | `Mob_Gardirop.fbx` | `Gardirop.prefab` | `Kapak_Sol`, `Kapak_Sag`, `Cekmece_Alt`, `AskiCubugu` | 1.584 |
| 13 | `Mob_CekmeceliDolap.fbx` | `CekmeceliDolap.prefab` | `Cekmece_1`, `Cekmece_2`, `Cekmece_3` | 2.524 |
| 14 | `Mob_OyuncakSandigi.fbx` | `B5_OyuncakSandigi.prefab` | `Kapak` (arka-üst menteşe) + içi oyuk gövde | 848 |
| 15 | `Yapi_DuvarPortmanto.fbx` | `KrdPortmanto.prefab` *(1-1 duvar paneli)* | `Tahta`, `Kancalar` (`-0.30/-0.02/+0.15/+0.38`), `Mont`, `Semsiye` (`~0.98×0.86 m`, `z=0.89..1.75 m`) | 2.068 |
