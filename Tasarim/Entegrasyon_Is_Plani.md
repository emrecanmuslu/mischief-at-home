# Entegrasyon iş planı (kolaydan zora, bağımlılığa göre)

> Durum (2026-12-19): Aşama 0 ve 1 bitti; Aşama 2 bitti (32 prefab model; 6 bilerek atlandı); Aşama 3 bitti (2026-12-20: Çamur/Buhar/Sigorta da modelli); Aşama 4 ve 5 yapıldı; 6 başlamadı. Biten aşamaların başına ✅ konur.

## Kararlar (kullanıcı, 2026-12-18)
- Kaza izi FBX'i bugünkü `CocukIzi` ile aynı şeyi yapıyorsa FBX ile değiştirilebilir; aynı değilse tamamlar.
- A/B/C/D oda şekilleri 1–40 bölümlerde rastgele dağıtılır; bölümler birbirini tekrar etmesin. Oda düzeni ve renk de değişebilir.
- Dünya 2 ve 3 aynı sürümde çıkar; önce bu iş planı.
- Gece işleri için `Gece_Yapilacaklar.md`: yalnız Türkçe yazılır, 9 dil "gece çevrilecek" diye listelenir; kullanıcı "gece işlerini yap" deyince toplu çevrilir.

## ✅ Aşama 0 — Zemin (2026-12-18) (en kolay, her şeyin önkoşulu)
- `Gece_Yapilacaklar.md` kökte oluşturulur (bölüm: yeni anahtarlar, hedef diller).
- Yönerge güncellenir: 4 karar işlenir; oda düzeni/renk kuralı eklenir.
- 136 FBX envanteri: gerçek sayı, boyut, üçgen sayısı, doku, kaynak betik var mı.
- Eski primitif prefab listesi çıkarılır ve yeni FBX ile eşleştirilir (eksik eşleşme raporu).

## ✅ Aşama 1 — Düşük risk, bağımsız işler (2026-12-18)
> Yapıldı: logo ana menüde; 38 simge `Arayuz/Doku/Simgeler/` içinde (kullanım Aşama 6'da); 14 SFX mono ogg olarak `Assets/_Oyun/Dunya23/Sesler/` içinde (Resources dışında: her yapıya girmesin; Aşama 6'da Dünya 2/3 Addressables grubuna alınıp bağlanır). Simgeler Sprite olarak içe aktarıldı (256, mipmap yok; eski simgelerle aynı).
- Resmî logo (ana menü başlığı/açılış) ve mağaza görselleri. **Uygulama ikonu değişmez: mevcut ikon kullanılır** (`AppIcon_1024.png` oyuna alınmaz; kullanıcı kararı 2026-12-18). Kod bağımlılığı yok.
- Dünya 2/3 UI simgeleri (38 PNG) `Simgeler/` standardına alınır.
- Ses efektleri (14 WAV) mono ogg yapılır; henüz bağlanmaz.
- Meta Ev planı ile GDD farklarının temizlenmesi (yalnız belge). ✅ 2026-12-19: oda seviyeyle açılır (tur 9), paylaşım/mağaza/takvim/sandık Meta Ev notları ve plan özeti GDD'ye işlendi.

## ✅ Aşama 2 — Mobilya yenileme (2026-12-18, kısmen; kalanlar aşağıda)
> **Yapıldı (gerçek modele geçti):** Klozet, Bahçe Bankı, Ayakkabılık, Küvet, Bahçe Kum Havuzu, Kedi Kulesi (son üçü eski sınır kutusuna oturtuldu; yuva/çapa yerinde). Zaten FBX tabanlıydı: Kanepe, Koltuk, Yatak, Masa, Sandalye, Dolap.
> **Açılır mobilyalar (2026-12-18, yeni parçalı FBX'ler `Araclar/Blender/acilir_mobilyalar_revize/`):** Gardırop, Çekmeceli Dolap, Buzdolabı, Ayna Dolabı ve Duvar Portmanto'su gerçek modele geçti; kapak/çekmece parçaları Acilir'e bağlı, kimlik/kilit/yuva korundu (araç: `Yaramaz/Entegrasyon/Açılır mobilyaları modele çevir`, SahneKurucu.AcilirDonustur.cs). Açılış yönü ve menteşe bilgisayarla hesaplandı, oyunda dokunarak denenmedi.
> **2c (aynı gün):** Kitaplık (derinlik ×1,56 esnetildi), KrdKonsol (aynalı üst parça alınmadı, 2 çekmece yan yana), iki Mutfak Tezgâhı, Lavabo (ayna dolabı parçaları alınmadı; FBX'te 2 kapak var, eski Acilir 1: ikincisi sabit kapalı) ve Ocak/Fırın (kapak X ekseninde, yön hesaplandı) da gerçek modele geçti.
> **2d:** Televizyon da geçti (FBX'in TV ve Ekran parçaları alınmadı, eski TV cihazı sehpada kaldı; sehpa genişliği ×0,65, iki çekmece de açılır — ikincisi 2026-12-19, Lavabo'nun ikinci kapağıyla birlikte `IkinciParca` ile kurulum hattında). **Bu 18 prefabta açık madde yok; Aşama 2'nin tamamı değil** (aşağıda kalan primitifler). Doğrulama (2026-12-18): 18 prefab için eksik script/kalan küp görseli/çarpıştırıcı/Yuva-model uyumu kontrol edildi; play modda 25 Acilir'e dokunma ışını ve açıl-kapan denendi. Bulunup düzeltilenler: kapaklar FBX düğümünün kendi dönüşü yüzünden yanlış eksende dönüyordu (artık parçanın yerel ekseni hesaplanır, `Kapak yönlerini düzelt` menüsü), Kitaplık alt gövde çarpıştırıcısı kapak tıklamasını engelliyordu (daraltıldı). Telefonda yine bakılacak.
> Araç: `Yaramaz/Entegrasyon/Küp mobilyaları modele çevir` (SahneKurucu.ModelDonustur.cs); oynanış parçalarına dokunmaz.
> **Kurulum hattına bağlandı (2026-12-19):** dönüşümler `SahneKurucu.EntegrasyonMobilyalari()` (menü `Yaramaz/Entegrasyon/Tüm mobilya dönüşümlerini uygula`) içinde; `İçeriği Kur`, `Yeni Plan · 40 bölümü kur` ve `Bölümleri Kur` prefabları küpten yeniden üretse bile bölümler kurulmadan önce yeniden gerçek modele çevrilir (Yönerge §1.1). Kitaplık alt çarpıştırıcı düzeltmesi de bu hattadır. Deneme: Kitaplık, Bank ve Küvet küp hâline döndürülüp hat çalıştırıldı; çıkan prefablar commit'tekiyle içerik olarak aynı. 18 prefabta kimlik/hedefKimlik listeleri dönüşüm öncesiyle aynı.
> **Kalan primitif (2026-12-19, tamamlandı):** 14 prefab gerçek modele geçti (`Araclar/Blender/mobilya_yenileme/uret_kalan.py` → `Mob_*.fbx`, önizlemeler `onizleme/mob_k*.png`; kurulum hattında, `EntegrasyonMobilyalari()`): **açılır** KapakliDolap, B2_TemizlikDolabi (kapak + kilit mandalı, içte sprey/sünger/şişe), KucukDolap (2 çekmece) — `AcilirModelDonustur` yeni `klasor` parametresiyle; **düz** Raf, MtfDuvarRafi (kavanozlar modelde), BanyoRafi (şampuanlar modelde), HavluAskisi, CamasirSepeti ve BahceCamasirSepeti (çamaşırlar modelde), B5_OyuncakSepeti (içi boş), BahceCamasirIpi (direk, ip, mandallı giysiler; giysiler oynanışta kullanılmıyor), B3_OrtuluMasa (yalnız masa), B1_Davul ve B3_KapiZili (model `Gorsel` altında; kapı zili inceleme sonrası duvara yaslı 10 x 16 x 3 cm plaka + pirinç basma düğmesi, sarkan borular kaldırıldı, `merkez` parametresiyle eski kutunun yerine ortalanır). `Donustur` yeni parametreleri: `korunan` (çocuk adları), `ebeveyn` (modelin konacağı çocuk), `carpismaEkle`; Yuva altındaki küpler (ipucu işareti) hep korunur; Canak3B görselleri de kalkar. **Korunan küpler:** B3_OrtuluMasa `Ortu` (B3_Ortu onu söker/gizler, `OrtuUst` rengini okur), Raf/MtfDuvarRafi/B5/Davul `Isaret`'leri. Kapı zilinde çarpıştırıcı yok (eskiden de yoktu, duvarda 2,1 m). Doğrulama: eksik script 0, ölçek ~1 (eksen doğru), yuvalar model yüzeyinde (fark ≤ 1,5 cm), play modda 4 Acilir'e dokunma ışını isabet etti, kapaklar/çekmeceler öne (-z) açıldı. **Atlananlar:** Bolme (mimari bölme duvar), B4_BuyukSaksi (zaten model), B3_Interkom (görünmez dokunma kutusu + açık/kapalı ışık noktaları; asıl interkom görseli oda kurulumunda), Sv8Akvaryum (cam/su/ışık, kısmen model), Sv8UykuCizelgesi ve Sv8YemCizelgesi (duvar panosu; resimli dil bağımsız ipucu küplerden çiziliyor, model yalnız çerçeve olurdu — anlam katmaz). Bilerek küp kalan parçalar: Buzdolabı mıknatısları, TV cihazı, Kilitli tezgâhın anahtar deliği, YnAgacTop/YnUyuyanBaba ek parçaları, örtülü masanın örtüsü. Telefonda ve bölümlerde bakılacak (tek regresyonda).
## Kalan sıra (kullanıcı kararı 2026-12-19: iş tekrarı olmasın)
1. ✅ Aşama 2 kalan (2026-12-19): 14 prefab modellendi ve kurulum hattına bağlandı; 6 gerekçeyle atlandı (yukarıda). Kullanıcı toplu bakacak.
2. ✅ Aşama 4 (2026-12-19): 6 oda × B/C/D (18 varyant, hepsi dışa) + sabit bölüm–şekil tablosu (24/40 şekilli, her oda tipinde dört şekil) kuruldu, kurulum hattına bağlandı; ayrıntı ve sapmalar `Tasarim/Asama4_Oda_Sekilleri_Plani.md` §7. Kullanıcı onay sayfasına toplu bakacak.
3. ✅ Dünya 1 tek regresyon (2026-12-19, Aşama 2 + 4 sonrası): `SeviyeTest.Regresyon(1, 40)` → 40/40 geçti (Seviye 11 ve 33'te yalnız DOTween uyarısı). Seviye 31 (Sv20) "saksı kırıldı" kazası bu koşuda çıkmadı; kök neden bulunamadı, ara sıra bulgusu açık.
4. ✅ Aşama 5 (Meta Ev, 2026-12-19): ayrıntı aşağıda. Sırada Aşama 6 (Dünya 2/3).
5. ✅ Aşama 6 (2026-12-19/20) TAMAM: bölüm 1 Dünya 2/3 mekanikleri + dünya altyapısı (aşağıda); bölüm 2 80 bölüm (41–120), `Tasarim/Asama6_Bolum_Paketleri.md` paketleriyle. Açık: Dünya 2/3 oda/eşya bağlantısının Addressables'a taşınması (bellek; kullanıcı sorusu).
   - ✅ Paket 1 (41–50, 2026-12-19): denetim 0/0, regresyon 10/10.
   - ✅ Paket 2 (51–60, 2026-12-19): denetim 0/0, regresyon 10/10.
   - ✅ Paket 3 (61–70, 2026-12-19): denetim 0/0, regresyon 10/10.
   - ✅ Paket 4 (71–80, 2026-12-19): denetim 0/0, regresyon 10/10.
   - ✅ Paket 5 (81–90, Dünya 3 başlangıcı, 2026-12-19): denetim 0/0, regresyon 10/10; yan oda duvar dekoru (Dünya 2 yan odalarına da).
   - ✅ Paket 6 (91–100, 2026-12-19): denetim 0/0, regresyon 10/10; açık hava odasında KAM 2'ye geçince yan manzara resmi gizlenir.
   - ✅ Paket 7 (101–110, 2026-12-20): denetim 0/0, regresyon 10/10.
   - ✅ Paket 8 (111–120, 2026-12-20): denetim 0/0, regresyon 10/10; 81–120 ve 41–80 toplu regresyon. **Aşama 6 tamam** (120 bölüm).
- Çamur/Buhar/Sigorta iz modelleri (yalnız görsel) araya serbestçe girer.

## Aşama 2 ayrıntısı (ilk plan)
- Önce kimlik/collider/bileşen koruyan tek bir prefab ile "pilot" (örn. Kanepe), ss ile onay.
- Sonra gruplar halinde: salon, mutfak, banyo, çocuk odası, bahçe; her grup sonunda ilgili bölümler oynanır.
- Hafif eşyalar (kırlent, kova, ütü…) ayrı `SurukleEsya` olarak bağlanır.
- `OrtakMalzeme.Uygula` çalıştırılır; renk paleti uyumu kontrol edilir.
- Çıktı: Dünya 1'de primitif mobilya kalmaz.

## ✅ Aşama 3 — Kaza izi (bağımlılık: Aşama 2 değil, `CocukIzi`)
- `kaza_izi` FBX'leri bugünkü 12 türün izleriyle karşılaştırılır (ss ile); aynıysa değiştir, farklıysa tamamla.
- Zayıf türler (Kopuk, Çamur, Minder, Kırılma, Buhar, Sigorta, Kedi) önce iyileştirilir.
- Dünya 2/3 kaza türleri bu aşamada eklenir (`KazaHissi.Tur`, `PaylasimKarti.Baslik`).

## Aşama 4 — Oda şekilleri ve çeşitlilik (bağımlılık: Aşama 2)
> **Durum (2026-12-19): yapıldı** — `SahneKurucu.OdaSekilleri.cs`, menü `Yaramaz/Entegrasyon/Oda şekillerini uygula`; sonuç, sapmalar, regresyon: `Tasarim/Asama4_Oda_Sekilleri_Plani.md` §7. Renk katmanı (oda başına 4 palet) bu aşamada yapılmadı: bölümlerin mevcut `tema`'sı kullanılıyor.
- 6 oda × 4 şekil için kurucu kod; kör nokta kuralı (%0, `KAM 1`) test edilir.
- 1–40 bölüm için her bölümün şekli/düzeni/rengi önceden belirlenmiş "rastgele" tohumla seçilir (oynanış tutarlı kalsın).
- Çözülebilirlik: şekil değişince eşyalar odada yerinde ve görüş hattında mı; `SeviyeTest` ile hepsi açılır.
- Risk: büyük; bölümler 10'arlık paketlerle yapılır, her paket oynanır.

## ✅ Aşama 5 — Meta Ev (bağımlılık: Aşama 2 ve 4)
- Evim girişi, bahçe adası panoraması, Düzenle ekranı; doğa/dekor FBX'leri yalnız Evim açılınca yüklenir.
- Yıldız ekonomisi, oda şekli satın alma (10★/15★/20★), bildirimler, kartpostal.

> **Durum (2026-12-19): yapıldı.** Kod: `OyunAkisi.Ev.cs` (giriş kartı, panorama, ada, gün saati), `OyunAkisi.EvDuzen.cs` (Düzenle, şekil, kartpostal), `EvOda.cs` (çokgen oda, yapılar, kurallar), `EvDuzenle.cs` (dene→al oturumu), `Ev.cs` (ekonomi, açılış, şekil kaydı); içerik `Yaramaz/Ev/İçeriği kur` (`Editor/EvIcerik.cs`).
> - **Giriş (tur 9 · B):** OYNA yanında camgöbeği "Evim" kartı (ilerleme N/M, alınabilir eşya rozeti, nabız). Kart ana menüde yalnız hafif `EvListesi.ozet`'i okur; oda varlıkları/modeller Evim açılınca yüklenir, kapanınca `UnloadUnusedAssets`.
> - **Panorama (tur 9 · A):** tek bahçe adası (çim + toprak katman), odalar yan yana; oklar/kaydırma, sayfa noktaları, etiket (ad, çubuk, "Tamamlandı" mührü → kartpostal), büyük düğme (Düzenle / kilitliyse "OYNA · Seviye N"). Kilitli oda: kapalı duvar + kiremit çatı + sallanan asma kilit. Gün saati (gündüz / akşam / gece yıldızlı gök, lamba parıltısı). Doğa FBX'leri: ağaç ×2, çalı, patika, kaya, bulut, çatı, kilit (`Prefablar/Ev`, Addressables `Ev/<ad>`; 2026-12-21'e dek `Resources/Ev/Modeller`).
> - **Odalar ve açılış:** Mutfak 1 · Salon 20 · Çocuk odası 40 · Koridor 60 · Banyo 80 · Yatak odası 100 (12–14 eşya; çapa eşya önce). Seviye ilerleyince yeni oda bir kez bildirilir (menü tostu + Evim rozeti + yerel bildirim adayı).
> - **Düzenle (tur 9 · A, dikişli çekmece + yüzen hap):** sekmeler Mobilya · Süs · Duvar · Zemin · Şekil; tutacakla 1 sıradan ızgaraya büyür. Eşya önce odada yarı saydam denenir (sürükle, ↻, yeşil/kırmızı taban), hap: ✕ · ↻ · envanter · "Al N★"/"Tamam". Kurallar: zemin/duvar/üst yüzey, kutu çakışması yok (iç içe geçme yok), halılar ayrı katman (mobilya halının üstüne konur), üst yüzey eşyaları ev sahibiyle taşınır, çocuk oturum boyunca kenara çekilir.
> - **Şekiller (A ücretsiz, B 10★, C 15★, D 20★):** Salon/Çocuk/Yatak: Klasik · L · Cumbalı · Köşesi kesik; Mutfak: Klasik · Ada tezgâhlı · Kiler nişli · Uzun galeri + bar; Koridor: Dar uzun · Merdiven sahanlıklı · Sekizgen · Ahşap kemerli; Banyo: Klasik · Spa platformlu · Cam duşakabinli · Çamaşır nişli. Önce önizlenir; sığmayan eşya sayısı söylenir, alınınca envantere döner (bedava yeniden konur). Alınan şekiller arasında ücretsiz geçiş.
> - **Ekonomi:** kazanılan yıldız (bölüm yıldızları) + ek (takvim 7. gün, sandık, reklam "+2★" günde sınırlı) − harcanan. Oda bitince +2 ipucu (kutu açılışı) ve kartpostal (fotoğraf, "YENİ ODA!" mührü, Paylaş → `PaylasimKarti.OdaPaylas`).
> - **Analytics:** `ev_open`, `star_spend` (eşya/şekil), `item_buy`, `shape_buy`, `room_complete`, `room_unlock`, `room_postcard`, `room_share`.
> - **Sapmalar:** (1) Bahçe odası bu aşamada yok (6 oda; Koridor merdiven şekli için eklendi). (2) Aşama 4 §7'deki çadır/ranza Meta Ev'e alınmadı (modeli yok). (3) Arka plan tepeleri (Ev_Tepe) adanın arkasında havada asılı göründüğü için kullanılmadı; yerine ada arka kenarında ağaç sırası. (4) ~~Mağazaya yıldız paketi eklenmedi~~ → 2026-12-20 eklendi (`yildiz_10/30/80`, dükkân panosunun yıldız kipi; ürünler mağaza konsolunda tanımlanmalı). (5) OYNA/Evim yerleşimi sahne kurucuda değil, çalışma anında (`EvDugmeKur`) yapılıyor. (6) ~~Eşyalar ilk denemede oda ortasına konur~~ → 2026-12-20: zemin mobilyası en yakın boş duvara yaslanır (`EvDuzenle.DuvaraYasla`), orta eşyaları ortaya; 2026-12-21: duvar eşyaları da odanın ortasına en yakın duvara göz hizasında asılır (`EvDuzenle.DuvaraAs`).

## Aşama 6 — Dünya 2 ve 3 (en zor, bağımlılık: 2, 3, 4)
- Önce 5+5 yeni mekanik koda; sonra 80 bölüm 10'arlık paketlerle.
- Her dünya ayrı Addressables grubu; AAB boyutu ölçülür.
- Pencere manzaraları, gölge tiyatrosu, tablolar, sesler bağlanır.

### Aşama 6 · bölüm 1 — mekanikler ve altyapı (2026-12-19, ✅)
- **Pencereler (KecePopUp):** Pompa, Fermuar, Vida, Kablo (fiş izleme, keçe cihaz çizimleri), BuharSil (gizli ipucu + %98 tam silme bonusu), TahtaCiz (eski oku sil, yeni ok çiz); Dünya 3: Frekans (gizli frekans + tuzak), DengeKule, DengeLabirent (ivmeölçer + parmak karma, bilye tuzağı). Ayarlar `PopUpTetik` durum dizisinden (`mod=…;bant=…;tohum=…`). Play'de her biri bir kez çözüldü (olaylar: sisirildi/patladi, fermuarKapali, vidaAcildi, kabloCekildi, buharTamSilindi, okDolap, frekansTuttu/yanlisFrekans, dengelendi/devrildi, labirentBitti).
- **Dünya bileşenleri:** SismeEsya, KokuBulutu, SuKaldirma, Dedektor + DedektorNokta + TuzakFirlatici, IsikYansima (Ayna / Gölge tiyatrosu, `Resources/Golgeler`). Geçici nesnelerle olayları doğrulandı (yansidi, kokuCekti, yuzdu, tuzakAcildi).
- **Ortak değişiklikler:** `BolumYoneticisi.KaliciDurum` D2/D3 durumları; `SiradakiAdimHedefi()`; kamera değiştirici dürtüsü (sıradaki adım öbür kameradaysa düğme sarı halkayla atar); `Zemin` yeni yüzeyler; `Ses.Klip/Klip3B`; `Dunya23Ses` (Addressables grubu `Dunya23`, 14 ses, tembel yükleme; menü `Yaramaz/Entegrasyon/Dünya 2-3 ses paketini kur`).
- **Kaza izi:** 8 yeni tür (BoyaKovasi, PatlakSimit, Kablo, Bant, Dondurma, YosunYengec, KumKovasi, Fincan) + paylaşım kartı başlıkları; `Kaza.iz` alanıyla bölüm verisinden seçilir. Görüntüyle doğrulandı.
- **Odalar:** `SahneKurucu.Dunya23Oda.cs` (Ebeveyn, Balkon, Çatı/garaj, Veranda, Plaj avlu; her birinin _B şekli + D2_YanOda). **Eşyalar:** `SahneKurucu.Dunya23Esya.cs`. İkisi de `İçeriği Kur` hattında.
- **Dünya altyapısı:** `BolumListesi.dunyalar` (ad, ilk grup, grup sayısı, renk); harita üstte dünya sekmeleri (kilitli dünyada sallanma + uyarı balonu); 15 grup (D2 b6–b10, D3 b11–b15). Menü `Yaramaz/Entegrasyon/Haritayı yeniden kur (dünyalar)`.
- **Bölüm paketleri:** `Tasarim/Asama6_Bolum_Paketleri.md` (80 bölüm, 8 paket × 10; ekleme yolu, kaza izi önerileri, riskler).
- **Sapmalar:** Denge pencereleri ayrı `DengePopUp.cs` yerine KecePopUp içinde (tek pencere kodu); KokuBulutu şerit yerine `Parcacik.Ucur` topakları; kum tepeciği `DokunEsya` yerine `DedektorNokta`; dünya adları geçiciydi ("Bizim Ev", "Koca Ev", "Yazlık") → 2026-12-20 "Ev Macerası", "Büyük Kaçış", "Kumsal Firarı"; sekmeler altta menü çubuğuyla çakıştığı için üstte. ~~Kum ayak sesi bağlı değil~~ → 2026-12-20: `Zemin.Tur.Kum` (plaj avlu varsayılanı, kum havuzu, kum dalgacıkları) + `Ses.Tur.AdimKum` (`Resources/Sesler/Adim/Kum`, 4 sentez klip).
- **Gerileme:** paylaşılan kod değiştiği için Seviye 16, 29, 40 `SeviyeTest.Regresyon` ile → 3/3 geçti.

## Her aşamada
- Küçük commit, gürültü (`ProjectSettings`, font, malzeme, Addressables) geri alınır.
- Yeni metinler Türkçe + İngilizce; öbür 9 dil `Gece_Yapilacaklar.md`'ye.
- Push yalnız kullanıcı isteyince.

### Aşama 3 ilerleme (2026-12-18)
- Kodla üretilen izler yerine `kaza_izi` FBX modelleri (`Resources/Karakter/KazaIzi/`) giydiriliyor; dosya yoksa kodlu yedek çalışır. Konum kemikte, yön çocuğun gövdesi gibi; malzemeler kopyalanır (Kaldir dosya malzemesini yok etmesin).
- Giydirilen ve oyunda görüntüyle doğrulananlar: Kopuk, Minder, Kedi (tüy), Abajur, Rulo, Yem, Krema (+ elde Ruj, Kırık parça: yerleşim ve temizlik doğrulandı).
- Yeni türler (`KazaHissi.Tur`): Abajur (kirilan lamba), Rulo (rulo), Yem (yem/yemlik/mama), Krema (kek/kekKasesi/kurabiye); başlıklar `PaylasimKarti.Baslik`'te, 9 dil çevirisi `Gece_Yapilacaklar.md`'de.
- ~~Modeli olmayan Çamur, Buhar, Sigorta izleri kodlu kalır~~ → 2026-12-20 modellendi (`kaza_izi/uret_asama3.py`): Çamur = saçta sıçrama + akıntılar, yüzde (alın, yanak, çene, burun) ve sağ elde kabarık çamur topakları (`Kaza_Camur_Yuz`, `Kaza_Camur_El`; leke katı da duruyor); Buhar = saçtan S kıvrımıyla yükselip tepede kabaran yarı saydam bulut, yavaşça döner (`Kaza_Buhar_Bulut`); Sigorta = kavrulmuş zikzak diken saç tutamları + yanak/burun/alında is topakları + başın çevresinde 3 kıvılcım (`Kaza_Sigorta_Sac`; `SacDik` ile birlikte). Topaklar Blender'da çocuğun yüzeyine ışın atılarak oturtuldu (disk yok).
- Bu üç model `CocukIzi.BindTak` ile takılır: kök = kemik × bindpose, yani model başın/elin o anki pozuna tam oturur (eğilmiş/koşan çocukta da). Eski `ModelTak` yalnız çocuğun yönünü kullandığından eğik başta yüz modelleri kayabilir; öbür izler istenirse aynı yola taşınabilir (mesh'leri T pozu koordinatında yeniden dışa aktarmak gerekir).
- İz modellerinin içe aktarımı sadeleştirildi (animasyon/iskelet/kamera/ışık yok); malzemeler çalışırken ortak aileye uyar (mat, metal yok; ıslak köpük/krema parlak). 2026-12-19: Hediye (nereye hediye), Kitap + dönen yıldız halka (kitaplık, kırılmasız), Çorap (çamaşır makinesi), Ter (lekesiz yakalanma: tv/dış kapı/baba) türleri eklendi; modeller artık Animator'ün önüne göre döner (önceden 180° ters). 13 türün görüntüsü kullanıcı onayına sunuldu.
- Dünya 2/3 kaza türleri (BoyaKovası, PatlakSimit, Kablo, Bant, Dondurma, Yosun/Yengeç, KumKovası, Fincan) Aşama 6'da, kazalar yazılırken eklenir; FBX'ler hazır.

## Kullanıcı kararları (2026-12-20)
1. **Erken yapılan adım da sayılır:** bölüm adımları sıra beklemeden önceden yapılmışsa sırası gelince geçilmiş sayılır.
2. **Oda prefabları Addressables'a** taşınacak; yalnız oynanan bölümün odası yüklenir.
3. **Oda şekilleri İÇE açılır:** dışa açılan cep yerine odanın kendisi şekil değiştirir; bölüm yerleşimleri buna göre yeniden yapılacak.
4. **Mutfak adası, kahvaltı barı, koridor merdiveni, cam duşakabin, spa platformu** bölümlere de konacak.
5. **Meta Ev'e yıldız paketi (IAP):** önerilen kimlikler `yildiz_10`, `yildiz_30`, `yildiz_80`.
6. **Meta Ev oda açılış seviyeleri** (1/20/40/60/80/100) ve panorama böyle kalır.
7. **Meta Ev'de yeni eşya** ilk konuşta en yakın boş duvara yaslanır (halı/masa gibi zemin ortası eşyaları ortaya).
8. **Dünya adları** "Macera bölümü" tarzı: 1 "Ev Macerası", 2 "Büyük Kaçış", 3 "Kumsal Firarı".
9. **Bölüm planı sapmaları tamamlanacak:** eksik modeller Blender'da yapılacak; 76 TV adımı, 80 pil + projeksiyon saati gizlisi, 97 gizli yıldız, 120 aile albümü gizlisi eklenecek; ikame modeller (küvet→kova, gramofon→radyo, tırmık→kürek, pusula→kurmalı yengeç) gerçeğiyle değiştirilecek.
10. **Kum zemin ayak sesi** eklenecek.
11. **Eski 13 kaza izi** `BindTak` yöntemine taşınacak.
12. **14 mobilya ve 13 iz modeli:** kullanıcı henüz bakmadı, onay bekliyor.

## Revize sırası (kullanıcı kararı 2026-12-20)
1. ✅ Küçük kararlar (400fc92…8a44fbb).
2. ✅ **Oda şekilleri içe + büyük yapılar bölümlere + bölüm sapmaları** (kararlar 3, 4, 9; 2026-12-20: 392d132 + sapma commit'i; ayrıntı `Asama4_Oda_Sekilleri_Plani.md` §8, `Asama6_Bolum_Paketleri.md` "Sapmalar tamamlandı").
3. ✅ **Gerçekçi çocuk hareketi** (2026-12-20: `HareketProfili`, Cocuk.Hareket.cs; yay dönüş, hızlanma/fren, eğilme, önce baş, Hiz karışım ağacı, uzanma ve ayak IK, nefes; süreler değişmedi, örnek regresyon geçti) (GTA/Sims gibi, robotik değil): hızlanma/yavaşlama, kalkış-duruş, yumuşak yay dönüşler, dönüşe ve koşuya beden eğimi, yerinde ayakla dönme, hız + dönüş açısına göre karışım, hedefe önce baş sonra beden dönmesi, yaklaşırken yavaşlayıp hizalanma ve el uzatma, ayak IK, boşta canlılık; önce/sonra kare dizisi, zamanlama ölçümü (paket/Mixamo yalnız onayla).
4. ✅ **Erken adım sayımı + oda prefabları Addressables'a + tek 1–120 regresyonu.** (2026-12-20: Revize 4a erken adım sayılır (`HazirGecis` kalıcı durum / 3 sn anlık pay, gizli ayrı geçiş, ipucu sıradaki eksik adım; `SeviyeTest.RegresyonErken`); Revize 4b oda **ve eşya** prefabları Addressables'a (`PrefabRef`, `BolumVarliklari` yükle→kur→bırak, `BolumPaket` grupları Bolum_Odalar/Esyalar/Ortak, kurucu ve derleme aracı kodla atar, çift kopya 0); regresyon 120/120; düzeltmeler: saksıyı tekmelenen terlik kırmaz, baloncuk döngüsü bölüm kapanınca durur. Sonraki: Meta Ev de Addressables'a (Resources ile 127 ortak varlık).)
4b. ✅ **Bölüm başlangıç akışı** (2026-12-20, 11 karar): (1) gece görüşü kurulumda, örtü altında anında; (2) plan anı dokunuşla geçilir, yıldızlı bölümde kısa; (3) tek parazit + tek kamera dönüşü; (4) kurulum yükleme örtüsü arkasında; (5) plan kartı çocuk uzanınca açılır; (6) hedefte ~1 sn yumuşak hale + ışıltı; (7) kamera geniş açıdan 0,5 sn içeri süzülür (zoom değişmez); (8) KAYIT rozeti ~1,5 sn "● Seviye N · Bölüm adı" etiketine döner; (9) "Hadi!": kart zıplar + yumuşak ses; (10) bitişte DEVAM doğrudan sonraki bölüm (aynı yükleme geçişi; son bölümde harita); (11) tam yükleme ekranı (`YuklemeEkrani`, en az 0,7 sn, önyüklüyse de aynı). Kod: `OyunAkisi.Giris.cs`; kazadan Yeniden dene ve mola→Baştan yüklemesiz. Örnek regresyon 10/10 geçti.
5. ✅ **Yukarıdan bölüm denetimi:** (2026-12-20: `KusBakisi.cs` + `Araclar/KusBakisi/`; 18 bölümde yerleşim düzeltmesi, çocuk–hayvan başlangıç kuralı; değerlendirme `KusBakisi_Degerlendirme.md`, başka yapay zekalar için paket `LevelDesign_Rapor/`) 120 bölümün hepsi için ortografik tepe görüntüsü (etkileşimli eşyalar adım sırasıyla numaralı, çocuk başlangıcı + yönü, kişiler, kamera görüş alanı, yan oda) ve her bölümün bölüm tasarımı incelemesi (eşyalar ulaşılır/görünür/gömülü mü, çocuk başlangıcı mantıklı mı, yürüme yolu, zorluk eğrisi, oda dolu/boş); düzeltmeler + etkilenen bölümlerin regresyonu.
6. ✅ **Kuşbakışı kararları:** (2026-12-20) küçük eşyalara görünüşü değiştirmeden büyük dokunma alanı (`Dokunma.KucukHedefSec`, en az ~48 px; çakışmada beklenen/yakın kazanır); gömülü BosKutu (kapak açısı) ve aile albümü (koltuktan uzak) düzeltildi; açılış kamerası çocuğu da kapsar; bölüm başında kamera çocuğu kadrajda tutar (`EvKamerasi.BaslangicTakip`, zoom değişmez); bırakma önceliği (yere konacak eşyada "Ver" yok, hedef yuva üstündeyse yuva kazanır, ipucu işareti çocuğun ardında da üstte çizilir); "önüne koy" durumunda çocuk hedefe yandan/kameraya doğru başlar (`BolumYoneticisi.OnuneKoy` + kuşbakışı uyarısı); 64 çamaşır ipi + asılı çarşaf, 36 bölme alçaldı, 16/19 tezgâh ipucu netleşti; belgeler (`Bolumler_Detayli`, `Asama6_Bolum_Paketleri`) bölümlere göre güncellendi.

## Açık işler (2026-12-20 sonu)
**IAP:** yıldız paketleri (`yildiz_10/30/80`, 0,99/2,49/5,99 USD, 11 dil) Play'de Etkin, RevenueCat `default` teklifinde paket; ASC'de "Prepare for Submission" — ilk tüketilir ürün olduğu için **bir sonraki iOS sürümüyle birlikte gönderilmeli**, sonra TestFlight'ta denenmeli.

**Kullanıcı telefonda bakacak:** yükleme ekranı + başlangıç akışı (ru/de/fr metin taşması dahil), bölüm başı kamera takibi, 13'te kapı önüne bırakma, küçük eşyalara dokunma, çocuk hareketi ve dönüş klipleri, gizli bitişler (80 pil-saat, 97 dinozor, 120 albüm) ve bedelli şalter (52/77/102/111; regresyon bu yolları denemiyor), kumandanın aç/kapat davranışı (D1'de çizgi film açıkken tekrar dokununca TV kapanır), pusula camı saydamlığı, merdiven/bar/spa yönü, ✅ kedi tüyü izi (2026-12-21: büyük topaklar göğüs/omuz/sırt, iki kol ve saçta, her bölge kendi kemiğinde; çevresinde birkaç tüy uçuşur), ✅ Günlük Hediye kendiliğinden açılması (2026-12-21: yalnız sakin ana menüde, günde bir; bölüm/Evim/harita geçişinde, başka pano/kart/yükleme/plan açıkken açılmaz — `OyunAkisi.MenuSakin`), Meta Ev gece yıldızları, dokunmatik sürükleme ve paylaşım.

**Kullanıcı onayı bekleyen:** 14 mobilya + 13 kaza izi modeli; Sv28 yeni yerleşimi (kitaplık + gardırop); gece seviyesinde hedef hale halkası (4b).

**Teknik kalanlar:** ✅ Meta Ev'i Addressables'a taşıma (2026-12-21: `EvVarliklari`, gruplar `Ev_Modeller`/`Ev_Esyalar`, modeller `Prefablar/Ev`; Resources ile çift kopya 127 → 10, kalan 10 Meta Ev dışı: shader/ortak malzeme); `Assets/_Oyun/Arsiv/Bolumler` eski biçimde (yeniden kaydedilmesin); ✅ duvara asılan Meta Ev eşyaları da en yakın duvara (2026-12-21: `EvDuzenle.DuvaraAs`, göz hizası korunur, gerçek genişlik duvar içinde, asılı eşya/mobilya/şekil yapısıyla çakışmaz); ✅ sapma modelleri 2500 üçgen altında (2026-12-21: aslında 5 model aşıyordu; Gramofon 3792→2422, Dinozor 3964→2465, Deniz yıldızı 3220→2106, Yumurta 2708→2384, Aile albümü 2684→2092; içte kalan görünmez yüzler silindi + segment sözlüğü `SEG`, decimate yok); ✅ açılış kadrajı (2026-12-21: çocuk + ilk hedef kamera uzayında birlikte ortalanır; sığmıyorsa başlangıç hedefe yaklaştırılır, en az 0,9 m yürüyüş; ilk adımın aracı sığarsa üçü birlikte, sığmazsa bakış hedefi kaçırmadan araca doğru kayar; zoom değişmez. "ilk hedef ilk karede değil" 10 → 1: Seviye 64 çarşaf kameranın dibinde, uygun başlangıç yok; aracı dışarıda kalan 39 bölüm `Loglar/KusBakisi.txt` "bilgi" satırlarında); yeni eşya eklenince `Yaramaz/Entegrasyon/Bölüm varlık paketini kur`. Yayından önce "Test: her şeyi sıfırla" kaldırılacak.

**Performans (`Tasarim/Performans_Analizi.md`, kararlar 2026-12-21):** ✅ paket 1 GPU + kademe (Bloom hafif, FXAA/MSAA çakışması, kullanılmayan URP özellikleri + StoreActions Discard, izleyici her kademede Yüksek → Orta → çizim ölçeği 0,65 → 30 kare, eski URP kopyası yok ediliyor, menü/harita/panolarda 30 – oyunda ve Evim'de 60 kare, yükleme örtüsü ve anne sinematik çekimi altında dünya kamerası çizmez). ✅ paket 2 sızıntı + GC + fizik (RobotSupurge/Parca/Saydamlastirici/MeshUretici önbellek temizliği, EsyaUyar sıfır tahsis, iz dörtgeni paylaşılan ağ, sürümde Debug.Log süzülür, çarpışma matrisi daraltıldı, Prebake Collision Meshes, MaxTimestep 0,05, yol haritası sınırı oda + 0,6 m ve aynı geometride yeniden fırınlanmaz, gölgelendirici ısıtma yükleme ekranında — liste `Yaramaz/Performans` menüsüyle yeniden kaydedilir). BaslangicSec fırınlanmadı (bilinçli değişkenlik). ✅ paket 3 varlık (CocukIzMesh 13.108 → 6.409 üçgen, saç tam; Kartpostal Resources'tan Addressables "Kartpostal" grubuna — yeni kare eklenince `Yaramaz/Entegrasyon/Kartpostal paketini kur`; arayüz-yalnız dokularda mip kapalı; FBX kamera/ışık/blendshape içe aktarma kapalı; URP/Lit malzemelerde GPU instancing; 30 cm altı durağan süs gölgesi her kademede kapalı. Zaten yapılmış bulunanlar: mobilde ASTC, 1024 sınırı, 3B seslerin mono olması. isReadable değişmedi: okunur 50 model çalışma zamanı birleştirmesinde). Kalan: paket 4 arayüz mimarisi (HaritaEkrani ayrı yükleme, Kece), paket 5 kullanılmayan paketler. Cihazda doğrulanacak: izleyicinin kademe düşürmesi, 30/60 geçişleri, menüde/haritada ısı ve pil.

**Seçilmeyenler (2026-12-20):** her bölüme merak eşyası eklemek; bırakılan ikameleri (51, 53, 57… ) gerçek modelle değiştirmek.

**Dış yorum:** `Tasarim/LevelDesign_Rapor/` başka yapay zekalara yorumlatılacak; gelen yorumlar `KusBakisi_Degerlendirme.md` ile birlikte değerlendirilecek.
✅ **Dış inceleme kararları (2026-12-21):** metin–nesne uyumsuzlukları (27 hortum, 93 fincan kulesi, 115/120 Veranda_B bahçe kapısı, 116 saksı, 118 kilit kapıda, 119 çamaşır makinesi); açıkta duran gizli eşyalar saklandı (45, 71, 74, 81, 97, 101, 104, 109; 73 ilk durumda gizli yok); D3 tekrarları çeşitlendi (86 oyuncak yengeç, 88 fırıldak, 98 deniz yıldızı, 99 balık yemi); gizlisi olmayan bölümlere gizli (11, 15, 22, 27, 33, 37, 60, 63, 78; 85 dikkat dağıtıcı); küçük eşyalara yerleşim ölçeği (`olcek` artık her eşyada: pil, elma, priz, interkom, gece lambası, top) ve büyük akvaryum düğmesi; 5'te KAM 2 kalktı; hız hedefi/anne sayacı uyumu (7, 15, 23, 34, 55, 95); ön adımlar (21 kapak, 22 kapı kilidi, 37 kurabiye, 47 soğan, 71 boya kovası, 87 ışık). Rapor aracı ölçüm kusurları düzeltildi (KAM 2 ölçümü, gece ışığı, saklı/inaktif eşya, alternatif/bedelli rol, 3 haneli adlar). Kalan: 9 dile çeviri (yeni/değişen 38 anahtar), 60/78/87 gibi zayıf bölümler telefonda denenmeli.
