# Meta Ev — Tasarım ve Plan (2026-12-16)

Kullanıcıyla soru-cevapla alınan kararlar. Yapım bu plana göre fazlar hâlinde.

## Kararlar
| Konu | Karar |
|---|---|
| Ne | **Ailenin evi, oda oda.** Yeni oda, önceki oda dolunca açılır; seviye eklendikçe oda eklenir (oyun 250+ seviyeye uzayacak). |
| Tempo | **~20 seviyede 1 oda.** Oda başı ~12 eşya, toplam ~50 yıldız (eşya 2–8 yıldız). 40 seviyede ~2 oda, 250 seviyede ~12 oda. |
| Oda sırası | Mutfak → Salon → Çocuk odası → Bahçe → Banyo → Yatak odası → Çatı katı → Garaj → Bodrum → … (içerik eklendikçe uzar). Oda boş duvar + zeminle başlar. |
| Para | **Yıldız harcanır.** Harcanabilir yıldız ayrı bakiye; **toplam kazanılan yıldız** (sandık eşiği, sıralama, harita) değişmez, harcamak ilerlemeyi geri almaz. |
| Yıldız kaynakları | Seviye (yeni kazanılan yıldız), takvim ve sandıkta yıldız, ödüllü reklamla yıldız (günde sınırlı), mağazada yıldız paketi. |
| Yerleştirme | **Serbest sürükle-bırak, görünmez ızgara:** eşya küçük kareli ızgaraya oturur, 90° döner; çakışırsa kırmızı, bırakılamaz (iç içe geçme yok). Yüzeyler: **zemin, duvar, eşya üstü** (masa/raf/dolap üstü). Alınan eşya envantere geri alınabilir (bedava), yeniden konabilir. |
| Canlılık | **Çocuk dolaşır:** yeni eşyaya koşup bakar, oyuncakla oynar, yatağa oturur. Başka karakter yok. |
| Oda bitince | Kutlama + **ipucu ödülü** + **oda kartpostalı** (bitmiş odanın fotoğrafı; paylaşılabilir). |
| Albüm | Kaza fotoğrafları albümü **ayrı kalır** (menüde kendi düğmesi; her 10 fotoğrafta rozet). |
| **Performans (kullanıcı kuralı)** | **Ana menü yalnız görüntüler.** Menüde yalnız son düzenlenen oda yüklenir, eşyalar statik birleştirilir, gerçek ışık/gölge yok, çocuk tek ve basit animasyonla. Alışveriş, ızgara, sürükleme, katalog modelleri yalnız **Düzenle** ekranı açılınca yüklenir ve kapanınca bırakılır. Menünün ağırlığı bugünkünden belirgin artmaz. |

> **Durum (2026-12-16):** ev ekranının görünümü beğenilmedi; "Evim" düğmesi gizli (`OyunAkisi.Start` içinde `EvDugmeKur` yorumda). Görünüm limit sıfırlanınca baştan tasarlanacak. **Mekanik hazır:**
> - `EvDuzenle` (Dunya/): bas-sürükle, görünmez ızgara, yüzey seçimi (eşya üstü → duvar → zemin), oda şekli + kutu çakışması (iç içe geçme yok), yeşil/kırmızı iz plakası, geçersizse eski yerine döner, Döndür (duvarda arka ↔ sol), uzun bas / Kaldır = envanter (üstündekiler de iner), pıt diye oturma (yaylanma, ses, titreşim).
> - Katalog (işlevsel, sade): kart = ad + fiyat/durum (Önce büyük eşya · N yıldız · Koy · Odada); satın al → odada ilk uygun yere konur.
> - Oda bitişi: bütün eşyalar alınınca +2 ipucu (kutu açılışı), sıradaki oda açılır, kamera ona geçer.
> - Yıldız kaynakları: sandık +2 yıldız, takvimin 7. günü +3 yıldız (2 katında 6), ev ekranında reklamla +2 yıldız (günde 3). Mağaza yıldız paketleri ve oda kartpostalı tasarımla birlikte.

## Ana sayfa görünümü (kullanıcı kararları 2026-12-16, 2. tur)
- **Ana sayfa eski halinde** (kullanıcı kararı 2026-12-16, 3. tur): pencerede seviye odası durur; ev yalnız pencerenin köşesindeki **"Evim"** düğmesiyle tam ekran açılır, **"Geri"** ile ana sayfaya dönülür.
- **Sims gibi 3B:** ev ekranı tam ekran 3B diorama. Ev **çimenli bahçe adasının** üstünde (altında toprak katmanı).
- **Evin bütünü + doğa (HTML örneği A+C):** adada bütün odalar birlikte durur; arkada katman katman tepeler, ağaçlar, güneş, bulutlar, kuşlar, kelebekler.
- **Sağa-sola kaydır:** kamera odadan odaya geçer (her seferinde bir oda ortada).
- **Kilitli oda:** duvarları kapalı, çatılı (tam ev gibi), üstünde kilit ve fiyat/koşul; içi görünmez. Açılınca çatı kalkar, ön duvarlar kesilir (Sims kesiti).
- **Her odanın şekli farklı** (L, uzun, köşesi kesik…): ızgara oda şekline göre maskelenir; yerleştirme ve tasarım oda şekline göre yapılır.
- **Modeller Blender'da** keçe tarzında üretilir (çalı, ağaç, taş, bulut, tepe, çatı); oyuna konmadan önce gösterilip onay alınır.

## Ekonomi taslağı (fazda ayarlanacak)
- Seviye başına ortalama ~2,4 yıldız → 20 seviye ≈ 48 yıldız ≈ 1 oda.
- Eşya fiyatı: küçük süs 2, orta eşya 4, büyük mobilya 6–8. Odanın "çapa" eşyası (ocak, kanepe, yatak) önce alınabilir, oda ondan sonra dolar.
- Takvim: haftada bir gün ipucu yerine yıldız (ör. 7. gün +3 yıldız). Sandık: ipucuyla birlikte +2 yıldız. Reklam: "+2 yıldız", günde 3. Mağaza: yıldız paketleri (fiyatlar mağaza fazında).
- Oda bitişi: +2 ipucu.

## Fazlar
1. **Veri ve ekonomi:** `Yildiz.Harcanabilir` bakiyesi (eski kayıtta: o ana dek kazanılan toplam), harcama/kazanma olayları, analitik (`star_spend`, `item_buy`, `room_complete`). Oda/eşya veri tipleri (`EvOdasi`, `EvEsyasi`: fiyat, yüzey, ızgara izi, model). Yerleşim kaydı (oda → eşya, hücre, yön) PlayerPrefs/JSON; bulut kaydına hazır.
2. **Menü görünümü (hafif):** menüde ayrı küçük sahne kökü; yalnız etkin oda, eşyalar `StaticBatching`, ışık yerine pişmiş/unlit keçe malzemesi, sabit kamera hafif nefes alır. Çocuk: basit boşta/bakma döngüsü + ara sıra yeni eşyaya yürüme (yalnız menü açıkken, gerisi kapalı). Menüde "Evi düzenle" düğmesi + harcanabilir yıldız sayacı; alınabilir eşya varsa düğmede nabız ve rozet.
3. **Düzenle ekranı:** açılınca oda + katalog yüklenir; alt şeritte oda kataloğu (keçe kartlar, fiyat, kilit/alındı). Satın al → eşya parmağın altında; ızgara, yüzey algılama (zemin/duvar/eşya üstü), 90° döndür, çakışma kırmızısı, bırak = pıt diye otur + toz + ses + titreşim; uzun bas = envantere geri. Kamera: iki parmakla yakınlaş, sınırlı döndür. Kapanınca kaydet, modelleri bırak.
4. **Oda akışı:** oda bitti kutlaması (konfeti, çocuk sevinir, +2 ipucu), kartpostal (odanın fotoğrafı, albüm benzeri kart, paylaş), sonraki oda açılışı (kapı açılır, yeni boş oda).
5. **İçerik — ilk iki oda:** Mutfak ve Salon, her biri ~12 eşya. Mevcut eşya modelleri (Esya/*.fbx; seviyelerde zaten var) önce kullanılır, eksikler Blender betiğiyle aynı keçe tarzında üretilir (onaya gösterilir). Duvar/zemin dokuları odaya göre.
6. **Yıldız kaynakları:** takvim/sandık yıldızı, ödüllü "+2 yıldız" (yer: "evdeki"), mağaza yıldız paketleri (Magaza ürünleri), çeviriler (11 dil), GDD.

## Bekleyen / sonra
- Oda sayısı seviye eklendikçe artar (her ~20 seviyeye bir oda). Oda bitince yeni oda yoksa "Yakında yeni oda!" kartı.
- Eşya renk seçenekleri (aynı eşyanın 2–3 rengi) ileride.
