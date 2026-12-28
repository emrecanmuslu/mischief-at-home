# Dünya 2 — 3B Eşya ve Mobilya Paketi (28 FBX)

`Tasarim/Dunya2_40Bolum_Plani.md` (§4) planına göre **Seviye 41–80** için üretilmiş tüm yeni 3B modellerdir.

## Teknik Standart (Mevcut `esya_modelle.py` ile %100 Uyumlu)

- **Birim & Eksen:** 1 birim = 1 metre, taban `z = 0`, ön yüz Blender `-Y` (Unity `-z`).
- **FBX Dışa Aktarım:** `apply_scale_options='FBX_SCALE_UNITS'`, `axis_forward='-Z'`, `axis_up='Y'`, `bake_space_transform=True`, `mesh_smooth_type='FACE'`, `path_mode='STRIP'`.
- **Çok Parçalı Yapı:** Her renk/işlev parçası **ayrı alt mesh nesnesi** olarak dışa aktarılır (`Govde`, `Sap`, `Kapak`, `Kulp`, `Etiket` vb.). Unity entegrasyonunda ister mevcut önizleme materyalleri doğrudan kullanılabilir, ister alt nesne adına göre oyunun paylaşımlı keçe/URP materyalleri bağlanabilir.
- **Mobil Optimizasyon:** Tüm modeller düşük üçgen bütçesiyle (67 – 1.568 üçgen, ortalama ~530 üçgen) üretilmiştir.
- **Üretim Scriptleri:** `uret_d2_parti1.py` (1–12) ve `uret_d2_parti2.py` (13–28).
- **4 Açılı Galeri:** `onizleme/galeri.html`

## Model Listesi (28 FBX)

### Etkileşimli Eşyalar (1–24)

| # | Dosya | Alt Parçalar (Child Meshes) | Üçgen | Hedef Seviyeler |
|---:|---|---|---:|---|
| 1 | `D2_ElPompasi.fbx` | `Govde`, `Taban`, `Metal`, `Sap`, `Hortum` | 652 | S41, 48F, 49, 56F… |
| 2 | `D2_SismeMinder.fbx` | `Govde`, `Serit`, `Sibop` | 1.268 | S41, 48F, 56F… |
| 3 | `D2_SismeHavuz.fbx` | `Govde`, `Serit`, `Taban` | 1.568 | S49, 62 |
| 4 | `D2_ParfumSisesi.fbx` | `Govde`, `Baslik`, `Pompa`, `Etiket` | 392 | S41, 65 |
| 5 | `D2_UykuMaskesi.fbx` | `Govde`, `Kirpik`, `Lastik` | 612 | S41 |
| 6 | `D2_Firilak.fbx` | `Sap`, `Kanat1`, `Kanat2`, `Kanat3`, `Kanat4`, `Dugme` | 184 | S42, 62 |
| 7 | `D2_TatilValizi.fbx` | `Govde`, `Kemer`, `Fermuar`, `Etiket1`, `Etiket2` | 384 | S43, 48F, 80F |
| 8 | `D2_GunesGozlugu.fbx` | `Cerceve`, `Cam`, `Kopru` | 704 | S43 |
| 9 | `D2_RuzgarCani.fbx` | `Govde`, `Can1`, `Can2`, `Ip` | 656 | S44, 62 |
| 10 | `D2_MandalKutu.fbx` | `Kutu`, `Mandal1`, `Mandal2`, `Mandal3`, `Mandal4` | 132 | S44 |
| 11 | `D2_MaketGemi.fbx` | `Govde`, `Guverte`, `Yelken`, `Bayrak` | 346 | S45 |
| 12 | `D2_KusYemligi.fbx` | `Govde`, `Cati`, `Taban`, `Delik`, `Yem` | 412 | S45, 58 |
| 13 | `D2_Tornavida.fbx` | `Sap`, `Bilezik`, `Mil` | 228 | S46, 51, 56F… |
| 14 | `D2_MekanikRobot.fbx` | `Govde`, `Bas`, `KolBacak`, `GozPanel`, `Kurma` | 848 | S46, 51 |
| 15 | `D2_BoyaKutusu.fbx` | `Kutu`, `Etiket`, `Boya`, `FircaSap`, `FircaKil` | 548 | S47, 59 |
| 16 | `D2_MasaVantilator.fbx` | `Govde`, `Dugmeler`, `Pervane`, `Kafes` | 924 | S52, 68 |
| 17 | `D2_KurabiyeTepsi.fbx` | `Tepsi`, `Kurabiye`, `Cikolata` | 972 | S53, 64 |
| 18 | `D2_SoganSepeti.fbx` | `Sepet`, `Sogan`, `Filiz` | 1.004 | S54, 71 |
| 19 | `D2_MakyajCantasi.fbx` | `Govde`, `Fermuar`, `Sus` | 352 | S55, 73 |
| 20 | `D2_UcluPriz.fbx` (v2, `uret_d2_priz.py`) | `Govde`, `Yuva`, `Delik`, `Topraklama`, `Anahtar`, `Fis1`, `Fis2`, `Fis3` | 2.860 | S52, 56, 60, 68, 72, 77, 79, 102, 111 |
| 21 | `D2_BuharliCam.fbx` | `Cerceve`, `Ayna`, `Buhar` | 72 | S60, 76 |
| 22 | `D2_KaraTahta.fbx` | `Cerceve`, `Tahta`, `Tebesir`, `Silgi` | 140 | S61, 77 |
| 23 | `D2_LavantaKesesi.fbx` | `Kese`, `Kurdele`, `Cicek` | 684 | S63, 78 |
| 24 | `D2_KampCadir.fbx` | `Govde`, `OnKanat`, `Direk`, `Fermuar` | 67 | S66, 80F |

### Oda Mobilyaları (25–28)

| # | Dosya | Alt Parçalar (Child Meshes) | Üçgen | Hedef Oda |
|---:|---|---|---:|---|
| 25 | `D2_CiftYatak.fbx` | `Iskelet`, `Silte`, `Yorgan`, `Yastik` | 688 | Ebeveyn Odası |
| 26 | `D2_MakyajMasasi.fbx` | `Govde`, `Cekmece`, `AynaCerceve`, `Ayna` | 512 | Ebeveyn Odası |
| 27 | `D2_CalismaTezgahi.fbx` | `Tabla`, `Ayak`, `Cekmece`, `Mengene` | 136 | Çatı / Garaj |
| 28 | `D2_KilerRafi.fbx` | `Direk`, `Raflar` | 96 | Kiler / Garaj |
