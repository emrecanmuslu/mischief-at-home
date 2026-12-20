# Dünya 3 — Büyükanne Yazlığı & Avlu 3B Paketi (24 FBX)

`Tasarim/Dunya3_40Bolum_Plani.md` (§4) planına göre **Seviye 81–120** için üretilmiş tüm yeni 3B modellerdir.

## Teknik Standart (Mevcut `esya_modelle.py` ile %100 Uyumlu)

- **Birim & Eksen:** 1 birim = 1 metre, taban `z = 0`, ön yüz Blender `-Y` (Unity `-z`).
- **FBX Dışa Aktarım:** `apply_scale_options='FBX_SCALE_UNITS'`, `axis_forward='-Z'`, `axis_up='Y'`, `bake_space_transform=True`, `mesh_smooth_type='FACE'`, `path_mode='STRIP'`.
- **Çok Parçalı Yapı:** Her renk/işlev parçası **ayrı alt mesh nesnesi** olarak dışa aktarılır (`Govde`, `Sap`, `Kulp`, `Goz`, `Koltuk` vb.).
- **Mobil Optimizasyon:** 180 – 1.588 üçgen aralığında, ortalama ~695 üçgen / model.
- **Üretim Scriptleri:** `uret_d3_parti1.py` (1–12), `uret_d3_parti2.py` (13–24, #21 hariç) ve `uret_d3_buyukanne.py` (#21 `Anne_kaynak.blend` tabanlı).
- **4 Açılı Galeri:** `onizleme/galeri.html`

## Model Listesi (24 FBX)

| # | Dosya | Alt Parçalar (Child Meshes) | Üçgen | Hedef Seviyeler / Oda |
|---:|---|---|---:|---|
| 1 | `D3_LastikTipa.fbx` | `Govde`, `Zincir` | 740 | S81, 88F, 89, 101, 104F… |
| 2 | `D3_SuKovasiDerin.fbx` | `Govde`, `Serit`, `Kulp`, `Tutamak` | 1.048 | S81, 88F, 104F, 118, 120F |
| 3 | `D3_DarBoru.fbx` | `Boru`, `Kelepce` | 796 | S89 |
| 4 | `D3_Dedektor.fbx` | `Baslik`, `Sap`, `Govde`, `Led` | 588 | S83, 88F, 92, 94, 103… |
| 5 | `D3_KumTepecigi.fbx` | `Kum`, `Kabuk` | 412 | S83, 88F, 94, 104F… |
| 6 | `D3_OyuncakYengec.fbx` | `Govde`, `Kiskac`, `Goz`, `GozBebek`, `Kurma` | 1.112 | S83, 88F, 116 |
| 7 | `D3_YayliPalyaco.fbx` | `Kutu`, `Kapak`, `Yay`, `Bas`, `Sapka`, `Yaka` | 804 | S92 |
| 8 | `D3_EskiRadyo.fbx` | `Govde`, `Izgara`, `Kadran`, `Dugme` | 296 | S84, 88F, 96F, 106, 110… |
| 9 | `D3_Telsiz.fbx` | `Govde`, `Ekran`, `Anten`, `Tus` | 180 | S100, 112F |
| 10 | `D3_FincanKulesi.fbx` | `Tepsi`, `Tabaklar`, `FincanTurkuaz`, `FincanMercan` | 1.132 | S85, 93, 96F, 105, 110… |
| 11 | `D3_CamFanus.fbx` | `Taban`, `Cam`, `Kum`, `Balik` | 864 | S99 |
| 12 | `D3_Kumbara.fbx` | `Govde`, `Burun`, `Detay` | 816 | S91, 103, 107, 113 |
| 13 | `D3_ElAynasi.fbx` | `Cerceve`, `Ayna` | 256 | S87, 96F, 104F, 109 |
| 14 | `D3_GolgeLambasi.fbx` | `Govde`, `Baslik`, `Ampul` | 348 | S97, 106, 115, 120F |
| 15 | `D3_PelusTavsan.fbx` | `Govde`, `Pembe`, `Goz` | 1.280 | S97, 106 |
| 16 | `D3_PelusBalina.fbx` | `Govde`, `Karin`, `Goz`, `Su` | 980 | S115, 120F |
| 17 | `D3_PlastikTekne.fbx` | `Govde`, `Kamara`, `Baca`, `Cam`, `Simit` | 822 | S81, 86, 111, 112F |
| 18 | `D3_PlajCantasi.fbx` | `Govde`, `Serit`, `Sap`, `Fermuar` | 404 | S86, 98, 108 |
| 19 | `D3_DenizKabugu.fbx` | `Kabuk`, `Inci` | 1.624 | S81, 89, 113 |
| 20 | `D3_GunesSapkasi.fbx` | `Hasir`, `Kurdele` | 776 | S104F |
| 21 | `D3_UyuyanBuyukanne.fbx` | `Buyukanne`, `Topuz`, `Koltuk`, `Minder` | 10.968 | S114, 120F (Yazlık Salon · `Anne_kaynak` kalitesi) |
| 22 | `D3_Sezlong.fbx` | `Iskelet`, `Minder`, `Yastik` | 448 | Plaj Avlu / Veranda |
| 23 | `D3_Ranza.fbx` | `Iskelet`, `Silte`, `Yorgan`, `Yastik` | 760 | Misafir Odası |
| 24 | `D3_Hamak.fbx` | `Iskelet`, `Kumas`, `Halat`, `Yastik` | 280 | Veranda |
