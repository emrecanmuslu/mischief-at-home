# Mischief at Home — Hazır Varlıklar & Entegrasyon Ana Rehberi (2026-12-17)

> **Amaç:** Başka bir yapay zekâ veya geliştirici Unity entegrasyonuna başladığında, tasarım/modelleme oturumunda üretilip **kullanıcı tarafından onaylanan** tüm 3B FBX modellerini, 2B görselleri, sesleri, UI taslaklarını ve zorunlu kuralları tek bakışta bulabilmesi için hazırlanmış ana haritadır.
> **Not:** Bu paketlerin tamamı `Araclar/` ve `Tasarim/` altında hazır beklemektedir; `Assets/_Oyun/` içine henüz aktarılmamıştır.

---

## 1. Zorunlu Entegrasyon Kuralları (Kullanıcı Kararları — 2026-12-17)

1. **Primitif Mobilya Yasağı:** Oyunda artık hiçbir mobilya Unity küp/silindir primitif prefabı olarak kullanılmaz. `Assets/_Oyun/Prefablar/Mobilya/` içindeki tüm eski primitif mobilyalar `Araclar/Blender/oda_yapilari/` + `Araclar/Blender/mobilya_yenileme/` içindeki FBX modellerle değiştirilir (eşleşme tablosu: `Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md` §7.1).
2. **Kaldırılabilir Hafif Eşya Ayrımı:** Oyunda ağır olmayan her eşya parmakla kaldırılabildiği (altına anahtar/ipucu saklanabildiği) için mobilya üzerindeki hiçbir hafif eşya (kırlent, yastık, kesme tahtası, kova, kürek, ütü, havlu, can simidi, saklama kutusu vb.) mobilya gövdesine birleşik olamaz. Bu parçalar FBX'lerde ayrı alt nesne (child mesh) olarak ayrılmıştır; gerekirse bağımsız `SurukleEsya` olarak bağlanır.
3. **Doku, Malzeme ve Renk Bütünlüğü:** Eski kalan eşyalar + yeni mobilyalar + Dünya 1–3 + Meta Ev + Kaza İzleri tek bir ortak URP/Lit (veya oyunun ortak mat-keçe/pastel) materyal ailesi, tutarlı pürüzlülük (keçe mat `~0.85–0.95`, ahşap `~0.68–0.80`, porselen/seramik `~0.18–0.28`) ve sıcak pastel-keçe renk paletiyle entegre edilir (`Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md` §7.2).
4. **Resmî Oyun Logosu:** Hem mağazada hem oyun içi ana menü/açılışta şeffaf logo `Tasarim/Magaza/Logo_MischiefAtHome.png` kullanılır.
5. **Oda Şekilleri & %0 Kör Nokta Kuralı:** 6 temel oda × 4 özgün kat planı = 24 oda düzeni (`Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md`). Tek kamera (`KAM 1`) ile kör nokta kalmamalıdır; kör nokta oluşturan bölme varsa `KAM 2` zorunludur.
6. **Açılır Kapak, Çekmece & İçi Oyuk Gövde Standardı (2026-12-18):** Kapaklı, çekmeceli veya yuvalı 14 mobilya FBX'inin tamamı hem kendi klasörlerinde günceldir hem de topluca `Araclar/Blender/acilir_mobilyalar_revize/` altında bulunur (`onizleme/galeri.html`). Hepsi içi oyuk gövde, menteşe-pivotlu kapaklar (`Kapak_*`, `FirinKapak`, `Kapak` — kulplar/cam/ayna child olarak bağlı) ve 3B içi oyuk çekmeceler (`Cekmece_*` + `*_IcKutu` + `*_Kulp`) ile hazırlanmıştır (`bake_space_transform=False`). `Acilir.cs` (`Tur.Kapak` / `Tur.Cekmece`) ve iç `Yuva` doğrudan bu alt nesnelere bağlanır.

---

## 2. Hazır 3B FBX Paketleri (`Araclar/Blender/`)

Tüm FBX'ler `esya_modelle.py` standardındadır: **1 birim = 1 m**, taban `z = 0`, ön yüz `-Y` (Unity `-Z`), ayrı parçalı child mesh'ler, mobil optimize poligon bütçesi, 4 açıdan görsel onaylı.

| Paket | Klasör Yolu | Adet | İçerik / Kullanım | Katalog & 4 Açılı Galeri |
|---|---|---:|---|---|
| **Primitif Mobilya Yenileme** | `Araclar/Blender/mobilya_yenileme/` | **13 FBX** | Mevcut oyundaki son 13 primitif mobilyanın FBX karşılıkları (`Mob_Kitaplik`, `Mob_Gardirop`, `Mob_CekmeceliDolap`, `Mob_OyuncakSandigi` açılır/içi oyuk revize) | `README.md` · `onizleme/galeri.html` |
| **Oda Şekilleri Yapı & Mobilya** | `Araclar/Blender/oda_yapilari/` | **22 FBX** | 24 oda kat planı yapıları + yenilenen büyük mobilyalar + tekil 1-1 mutfak/banyo/koridor prefabları (`Yapi_MutfakTezgahTekil`, `Yapi_MutfakOcakFirin`, `Yapi_AynaDolabi`, `Yapi_DuvarPortmanto`). Toplu revize kopyaları: `Araclar/Blender/acilir_mobilyalar_revize/` (15 FBX) | `README.md` · `onizleme/galeri.html` · `onizleme_acilir/galeri.html` |
| **Çocuk Kaza İzleri (Dünya 1–3)** | `Araclar/Blender/kaza_izi/` | **25 FBX** | `Head` / `Spine2` / `Spine3` / `RightHand` kemik-pivotlu kaza aksesuarları (17 Dünya 1 + 8 Dünya 2 & 3) | `README.md` · `onizleme/galeri.html` |
| **Dünya 2 Eşya & Dekor** | `Araclar/Blender/dunya2/` | **30 FBX** | Seviye 41–80 için 28 etkileşimli eşya/mobilya + 2 kiler dekoru (`D2_UtuMasasi`, `D2_KurutmaAski`) | `README.md` · `onizleme/galeri.html` |
| **Dünya 3 Eşya & Dekor** | `Araclar/Blender/dunya3/` | **27 FBX** | Seviye 81–120 için 24 etkileşimli eşya/mobilya (`D3_UyuyanBuyukanne` ve düzeltilmiş `D3_OyuncakYengec` dahil) + 3 yazlık dekor (`D3_PlajSemsiyesi`, `D3_CanSimidiDiregi`, `D3_PorselenVitrin`) | `README.md` · `onizleme/galeri.html` |
| **Meta Ev Doğa & Dış Cephe** | `Araclar/Blender/meta_ev/` | **9 FBX** | Bahçe adası panoraması için ağaç, çam, çiçekli çalı, taş patika, kaya, bulut, tepe, kilitli çatı, asma kilit | `README.md` · `onizleme/galeri.html` |
| **Meta Ev İç Dekor** | `Araclar/Blender/meta_ev_dekor/` | **14 FBX** | Meta Ev odaları için saksılar, halı, lamba, tablo, raf, saat, minder, sepet vb. iç dekorlar | `README.md` · `onizleme/galeri.html` |

---

## 3. Hazır 2B Görsel, Ses ve Mağaza Paketleri

| Paket | Klasör Yolu | Adet | Açıklama |
|---|---|---|---|
| **Dünya 2 & 3 UI Simgeleri** | `Araclar/Arayuz/dunya23_simgeler/` | **38 PNG** | 256×256 şeffaf düz beyaz siluet simgeler (`Simgeler/` standardı) |
| **Pencere & Dış Manzaralar** | `Araclar/Sus/dunya23_manzara/` | **5 PNG** | `Pencere_Ebeveyn`, `Balkon_Arka`, `Pencere_Cati`, `Veranda_Arka`, `Plaj_Arka` |
| **Dünya 3 Gölge Tiyatrosu** | `Araclar/Sus/dunya3_golgeler/` | **5 PNG** | `IsikYansima(Golge)` için yumuşak kenarlı siluetler |
| **Dünya 2 & 3 Duvar Tabloları** | `Araclar/Sus/dunya23_tablolar/` | **4 PNG** | Pastel çerçeveli yazlık / ev duvar tabloları |
| **Dünya 2 & 3 Ses Efektleri** | `Araclar/Ses/dunya23_sesler/` | **14 WAV** | 44.1 kHz mono telifsiz prosedürel SFX + `galeri.html` dinleyici |
| **Mağaza & Resmî Logo Paketi** | `Tasarim/Magaza/` | **8 PNG + MD** | `Logo_MischiefAtHome.png`, `AppIcon_1024.png`, `FeatureGraphic_Wide.png`, `Promo_01..05.png`, `Magaza_Metinleri.md`, `Reklam_Senaryolari.md` |

---

## 4. Ana Tasarım & Plan Dokümanları (`Tasarim/` ve Kök)

| Doküman | İçerik |
|---|---|
| `GDD.md` | Tüm oyun kurallarının ve kararların ana kaynağı |
| `Tasarim/Meta_Ev_Plani.md` | Meta Ev ana menü girişi (B), bahçe adası görünümü (A), düzenle ekranı (A) kararları (`Tasarim/UI_Taslaklar/tur9/`) |
| `Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md` | 24 oda şekli (A/B/C/D), 3 katmanlı simetri sistemi, eski→yeni prefab değişim tablosu ve doku bütünlüğü kuralları (`Araclar/Blender/oda_sekilleri/onizleme/tum_odalar_abcd.html`) |
| `Tasarim/Dunya2_40Bolum_Plani.md` | Seviye 41–80 tam teknik şartname, 5 yeni mekanik, 40 seviye tablosu |
| `Tasarim/Dunya3_40Bolum_Plani.md` | Seviye 81–120 tam teknik şartname, 5 yeni mekanik, 40 seviye tablosu |
| `Tasarim/Ek_Gorsel_Paket_Galeri.html` | Dünya 2 & 3 simge, gölge, tablo, manzara görsellerinin tek sayfa özeti |
