# Meta Ev — Tasarım ve Plan (2026-12-16)

Kullanıcıyla soru-cevapla alınan kararlar. Yapım bu plana göre fazlar hâlinde.

## Kararlar
| Konu | Karar |
|---|---|
| Ne | **Ailenin evi, oda oda.** Yeni oda **Seviye N'de açılır** (2026-12-17 tur 9 kararı; eskiden "önceki oda dolunca"), yıldızla alınmaz; seviye eklendikçe oda eklenir (oyun 250+ seviyeye uzayacak). |
| Tempo | **~20 seviyede 1 oda.** Oda başı ~12 eşya, toplam ~50 yıldız (eşya 2–8 yıldız). 40 seviyede ~2 oda, 250 seviyede ~12 oda. |
| Oda sırası | Mutfak → Salon → Çocuk odası → Bahçe → Banyo → Yatak odası → Çatı katı → Garaj → Bodrum → … (içerik eklendikçe uzar). Oda boş duvar + zeminle başlar. |
| Para | **Yıldız harcanır.** Harcanabilir yıldız ayrı bakiye; **toplam kazanılan yıldız** (sandık eşiği, sıralama, harita) değişmez, harcamak ilerlemeyi geri almaz. |
| Yıldız kaynakları | Seviye (yeni kazanılan yıldız), takvim ve sandıkta yıldız, ödüllü reklamla yıldız (günde sınırlı), mağazada yıldız paketi. |
| Yerleştirme | **Serbest sürükle-bırak, görünmez ızgara:** eşya küçük kareli ızgaraya oturur, 90° döner; çakışırsa kırmızı, bırakılamaz (iç içe geçme yok). Yüzeyler: **zemin, duvar, eşya üstü** (masa/raf/dolap üstü). Alınan eşya envantere geri alınabilir (bedava), yeniden konabilir. |
| Canlılık | **Çocuk dolaşır:** yeni eşyaya koşup bakar, oyuncakla oynar, yatağa oturur. Başka karakter yok. |
| Oda bitince | Kutlama + **ipucu ödülü** + **oda kartpostalı** (bitmiş odanın fotoğrafı; paylaşılabilir). |
| Albüm | Kaza fotoğrafları albümü **ayrı kalır** (menüde kendi düğmesi; her 10 fotoğrafta rozet). |
| **Performans (kullanıcı kuralı)** | **Ana menü yalnız görüntüler.** Menüde yalnız son düzenlenen oda yüklenir, eşyalar statik birleştirilir, gerçek ışık/gölge yok, çocuk tek ve basit animasyonla. Alışveriş, ızgara, sürükleme, katalog modelleri yalnız **Düzenle** ekranı açılınca yüklenir ve kapanınca bırakılır. Menünün ağırlığı bugünkünden belirgin artmaz. |

> **Durum (2026-12-19, Entegrasyon Aşama 5): tur 9 tasarımıyla yeniden yapıldı** — OYNA yanında Evim kartı, bahçe adası panoraması (gün saati), dikişli çekmeceli Düzenle (önce dene sonra al, yüzen hap), oda şekli satın alma (A/B/C/D), 6 oda (Mutfak 1 · Salon 20 · Çocuk 40 · Koridor 60 · Banyo 80 · Yatak 100), kartpostal + paylaşım. Ayrıntı ve sapmalar: `Tasarim/Entegrasyon_Is_Plani.md` Aşama 5. Mağaza yıldız paketi hâlâ yok (ürün tanımı bekliyor). Aşağıdaki 2026-12-16 notu tarihçedir.
>
> **Durum (2026-12-16):** ev ekranının görünümü beğenilmedi; "Evim" düğmesi test için açık (oyun yayında değil). Görünüm limit sıfırlanınca baştan tasarlanacak. **Mekanik hazır:**
> - `EvDuzenle` (Dunya/): bas-sürükle, görünmez ızgara, yüzey seçimi (eşya üstü → duvar → zemin), oda şekli + kutu çakışması (iç içe geçme yok), yeşil/kırmızı iz plakası, geçersizse eski yerine döner, Döndür (duvarda arka ↔ sol), uzun bas / Kaldır = envanter (üstündekiler de iner), pıt diye oturma (yaylanma, ses, titreşim).
> - Katalog (işlevsel, sade): kart = ad + fiyat/durum (Önce büyük eşya · N yıldız · Koy · Odada); satın al → odada ilk uygun yere konur.
> - Oda bitişi: bütün eşyalar alınınca +2 ipucu (kutu açılışı) ve oda kartpostalı; sıradaki oda seviyesi gelmişse açıktır, kamera ona geçer.
> - Yıldız kaynakları: sandık +2 yıldız, takvimin 7. günü +3 yıldız (2 katında 6), ev ekranında reklamla +2 yıldız (günde 3). Mağaza yıldız paketleri ve oda kartpostalı tasarımla birlikte.

## Ana sayfa görünümü (kullanıcı kararları 2026-12-16, 2. tur · 2026-12-17 tur 9)
- **Ana sayfa girişi — Tur 9 · B "OYNA'nın yanında ikili aksiyon"** (kullanıcı kararı 2026-12-17, taslak `Tasarim/UI_Taslaklar/tur9/anamenu_evim.html`): pencerede seviye odası sade kalır (`SALON · KAM 1`); alttaki **OYNA** düğmesi hafif sola çekilir, sağına aynı yükseklikte çamgöbeği keçe **Evim** kartı gelir (ev simgesi + `Evim` + aktif oda `N/12` ilerlemesi + alınabilir eşya varsa kırmızı sayı rozeti). Dokununca Evim tam ekran açılır, **"Geri"** ile ana sayfaya dönülür. Alt sıradaki 4 yuvarlak düğme (Bölümler, Günlük, Sandık, Ayarlar) değişmez.
- **Genel görünüm seçimi — Tur 9 · A "Bahçe adası panoraması"** (kullanıcı kararı 2026-12-17, taslak `Tasarim/UI_Taslaklar/tur9/evim.html`):
  - **İki ayrı mod:** genel görünümde açık odaya (ya da alttaki **Düzenle** düğmesine) dokunulunca kamera aynı izometrik açıda odaya yaklaşır ve Düzenle moduna geçer.
  - **Yerleşim:** bütün ev tek çimenli bahçe adasının üstünde (altında toprak katmanı); odalar ip gibi düz değil hafif zikzak/basamaklı, aralarında ağaç, çalı ve taş patika. Sağa-sola kaydırınca kamera odadan odaya geçer, komşu odalar kenardan görünür.
  - **Oda etiketi:** ortadaki odanın altında keçe etiket (oda adı + `7/12 eşya` ilerleme çubuğu; bitmiş odada "Tamamlandı ✓" mührü). Altında büyük **Düzenle** düğmesi (alınabilir eşya rozetiyle) ve sayfa noktaları.
  - **Kilitli oda:** kapalı duvarlı, çatılı (tam ev gibi), üstünde sallanan asma kilit + **"Seviye N'de açılır"** koşulu (yıldızla alınmaz). Alttaki büyük düğme `OYNA · Seviye X`'e döner.
  - **Üst bar:** solda Geri, ortada `Evim` başlığı, sağ üstte harcanabilir yıldız sayacı ve hemen altında küçük **`+2★ ▶`** ödüllü reklam düğmesi (günde 3 hak noktası).
  - **Atmosfer:** gökyüzü ve oda ışıkları **cihaz saatine göre** gündüz (06–17) / akşam (17–20) / gece (20–06) değişir; akşam ve gecede oda lambaları/TV sıcak ışık yayar.
- **Düzenle ekranı seçimi — Tur 9 · A "Dikişli çekmece + üstten yüzen hap"** (kullanıcı kararı 2026-12-17, taslak `Tasarim/UI_Taslaklar/tur9/duzenle.html`):
  - **Üst bar:** solda Geri (Evim genel görünümüne döner), ortada oda adı + `N/12 eşya` mini ilerleme çubuğu, sağda harcanabilir yıldız sayacı ve altında `+2★ ▶` ödüllü reklam düğmesi.
  - **Alt çekmece (katalog):** krem keçe alt çekmece, üstte tutacak (yukarı çekilince/dokunulunca 1 sıradan 2–3 sıralı tam ızgaraya büyür) ve 4 kategori sekmesi (`Mobilya`, `Süs`, `Duvar`, `Zemin`). Kartlarda: eşya görseli + kısa ad + yıldız fiyatı (alınmışsa `"Odada"` veya `"Koy"` rozeti).
  - **Çekmece gizlenme kuralı:** katalogdan bir eşya seçilince (veya odadaki mevcut bir eşyaya dokunulunca) **alt çekmece aşağı kayıp gizlenir**; oyuncu yerleştirip onaylayınca ya da vazgeçince **çekmece geri gelir**.
  - **Önce dene, sonra al + yüzen hap:** yeni eşya odada yarı saydam önizlenir; yalnız yerleştirme sırasında zeminde hafif noktalı keçe ızgara ve eşyanın altında yeşil/kırmızı iz plakası belirir. Eşyanın hemen üstünde konuşma balonu gibi tek satır yüzen keçe hap barı çıkar: `✕` (vazgeç), `↻` (90° döndür), odadaysa `📦` (envantere kaldır), `✓ Al N★` / `✓ Tamam`.
- **Her odanın şekli farklı** (L, uzun, köşesi kesik…): ızgara oda şekline göre maskelenir; yerleştirme ve tasarım oda şekline göre yapılır. **Oda Şekli (Kat Planı) Seçimi & 3 Katmanlı Simetri Sistemi (2026-12-17):** Oyuncu Meta Ev'de her oda için **Tip A (Klasik, ücretsiz)**, **Tip B (L-Tipi, 10★)**, **Tip C (Cumbalı, 15★)** ve **Tip D (45° Köşe Kesik, 20★)** kat planlarını yıldızla açabilir; aynı 4 şekil ve 3 katmanlı simetri/yaşayan ev yerleşim kuralları 1–40 bölümlerinde de geçerlidir (bkz. `Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md`, görsel prototipler `Araclar/Blender/oda_sekilleri/onizleme/salon_abcd.html`).
- **Modeller Blender'da** keçe tarzında üretilir (çalı, ağaç, taş, bulut, tepe, çatı); oyuna konmadan önce gösterilip onay alınır. **Onaylandı (2026-12-17):** 9 adet detaylandırılmış stilize FBX `Araclar/Blender/meta_ev/` klasöründe hazır (`Ev_Agac_Yuvarlak`, `Ev_Agac_Cam`, `Ev_Cali_Cicekli`, `Ev_Tas_Patika`, `Ev_Tas_Kaya`, `Ev_Bulut`, `Ev_Tepe`, `Ev_Kilitli_Cati`, `Ev_Asma_Kilit`; 4 açılı önizlemeler `onizleme/galeri.html`, tablo `README.md`).

## Ekonomi taslağı (fazda ayarlanacak)
- Seviye başına ortalama ~2,4 yıldız → 20 seviye ≈ 48 yıldız ≈ 1 oda.
- Eşya fiyatı: küçük süs 2, orta eşya 4, büyük mobilya 6–8. Odanın "çapa" eşyası (ocak, kanepe, yatak) önce alınabilir, oda ondan sonra dolar.
- Takvim: haftada bir gün ipucu yerine yıldız (ör. 7. gün +3 yıldız). Sandık: ipucuyla birlikte +2 yıldız. Reklam: "+2 yıldız", günde 3. Mağaza: yıldız paketleri (fiyatlar mağaza fazında).
- Oda bitişi: +2 ipucu.

## Fazlar
1. **Veri ve ekonomi:** `Yildiz.Harcanabilir` bakiyesi (eski kayıtta: o ana dek kazanılan toplam), harcama/kazanma olayları, analitik (`star_spend`, `item_buy`, `room_complete`). Oda/eşya veri tipleri (`EvOdasi`, `EvEsyasi`: fiyat, yüzey, ızgara izi, model). Yerleşim kaydı (oda → eşya, hücre, yön) PlayerPrefs/JSON; bulut kaydına hazır.
2. **Menü görünümü (hafif)** — *2026-12-17 tur 9 · B ile değişti: pencere sade kalır, giriş OYNA yanındaki Evim kartı; aşağıdaki menü sahnesi yalnız Düzenle ekranı için geçerli:* menüde ayrı küçük sahne kökü; yalnız etkin oda, eşyalar `StaticBatching`, ışık yerine pişmiş/unlit keçe malzemesi, sabit kamera hafif nefes alır. Çocuk: basit boşta/bakma döngüsü + ara sıra yeni eşyaya yürüme (yalnız menü açıkken, gerisi kapalı). Menüde "Evi düzenle" düğmesi + harcanabilir yıldız sayacı; alınabilir eşya varsa düğmede nabız ve rozet.
3. **Düzenle ekranı:** açılınca oda + katalog yüklenir; alt şeritte oda kataloğu (keçe kartlar, fiyat, kilit/alındı). Satın al → eşya parmağın altında; ızgara, yüzey algılama (zemin/duvar/eşya üstü), 90° döndür, çakışma kırmızısı, bırak = pıt diye otur + toz + ses + titreşim; uzun bas = envantere geri. Kamera: iki parmakla yakınlaş, sınırlı döndür. Kapanınca kaydet, modelleri bırak.
4. **Oda akışı:** oda bitti kutlaması (konfeti, çocuk sevinir, +2 ipucu), kartpostal (odanın fotoğrafı, albüm benzeri kart, paylaş), sonraki oda açılışı (kapı açılır, yeni boş oda).
5. **İçerik — ilk iki oda:** Mutfak ve Salon, her biri ~12 eşya. Mevcut eşya modelleri (Esya/*.fbx; seviyelerde zaten var) önce kullanılır, eksikler Blender betiğiyle aynı keçe tarzında üretilir (onaya gösterilir). Duvar/zemin dokuları odaya göre.
6. **Yıldız kaynakları:** takvim/sandık yıldızı, ödüllü "+2 yıldız" (yer: "evdeki"), mağaza yıldız paketleri (Magaza ürünleri), çeviriler (11 dil), GDD.

## Bekleyen / sonra
- Oda sayısı seviye eklendikçe artar (her ~20 seviyeye bir oda). Oda bitince yeni oda yoksa "Yakında yeni oda!" kartı.
- Eşya renk seçenekleri (aynı eşyanın 2–3 rengi) ileride.
