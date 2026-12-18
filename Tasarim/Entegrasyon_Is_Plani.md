# Entegrasyon iş planı (kolaydan zora, bağımlılığa göre)

> Durum: Aşama 0 başladı (2026-12-18). Biten aşamaların başına ✅ konur.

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
> Yapıldı: logo ana menüde; 38 simge `Arayuz/Doku/Simgeler/` içinde (kullanım Aşama 6'da); 14 SFX mono ogg olarak `Resources/Sesler/Dunya23/` içinde (bağlama Aşama 6'da).
- Resmî logo (ana menü başlığı/açılış) ve mağaza görselleri. **Uygulama ikonu değişmez: mevcut ikon kullanılır** (`AppIcon_1024.png` oyuna alınmaz; kullanıcı kararı 2026-12-18). Kod bağımlılığı yok.
- Dünya 2/3 UI simgeleri (38 PNG) `Simgeler/` standardına alınır.
- Ses efektleri (14 WAV) mono ogg yapılır; henüz bağlanmaz.
- Meta Ev planı ile GDD farklarının temizlenmesi (yalnız belge).

## ✅ Aşama 2 — Mobilya yenileme (2026-12-18, kısmen; kalanlar aşağıda)
> **Yapıldı (gerçek modele geçti):** Klozet, Bahçe Bankı, Ayakkabılık, Küvet, Bahçe Kum Havuzu, Kedi Kulesi (son üçü eski sınır kutusuna oturtuldu; yuva/çapa yerinde). Zaten FBX tabanlıydı: Kanepe, Koltuk, Yatak, Masa, Sandalye, Dolap.
> **Açılır mobilyalar (2026-12-18, yeni parçalı FBX'ler `Araclar/Blender/acilir_mobilyalar_revize/`):** Gardırop, Çekmeceli Dolap, Buzdolabı, Ayna Dolabı ve Duvar Portmanto'su gerçek modele geçti; kapak/çekmece parçaları Acilir'e bağlı, kimlik/kilit/yuva korundu (araç: `Yaramaz/Entegrasyon/Açılır mobilyaları modele çevir`, SahneKurucu.AcilirDonustur.cs). Açılış yönü ve menteşe bilgisayarla hesaplandı, oyunda dokunarak denenmedi.
> **2c (aynı gün):** Kitaplık (derinlik ×1,56 esnetildi), KrdKonsol (aynalı üst parça alınmadı, 2 çekmece yan yana), iki Mutfak Tezgâhı, Lavabo (ayna dolabı parçaları alınmadı; FBX'te 2 kapak var, eski Acilir 1: ikincisi sabit kapalı) ve Ocak/Fırın (kapak X ekseninde, yön hesaplandı) da gerçek modele geçti.
> **2d:** Televizyon da geçti (FBX'in TV ve Ekran parçaları alınmadı, eski TV cihazı sehpada kaldı; sehpa genişliği ×0,65, iki çekmeceden biri açılır, ikincisi sabit). **Aşama 2'de açık madde yok.** Doğrulama (2026-12-18): 18 prefab için eksik script/kalan küp görseli/çarpıştırıcı/Yuva-model uyumu kontrol edildi; play modda 25 Acilir'e dokunma ışını ve açıl-kapan denendi. Bulunup düzeltilenler: kapaklar FBX düğümünün kendi dönüşü yüzünden yanlış eksende dönüyordu (artık parçanın yerel ekseni hesaplanır, `Kapak yönlerini düzelt` menüsü), Kitaplık alt gövde çarpıştırıcısı kapak tıklamasını engelliyordu (daraltıldı). Telefonda yine bakılacak.
> Araç: `Yaramaz/Entegrasyon/Küp mobilyaları modele çevir` (SahneKurucu.ModelDonustur.cs); oynanış parçalarına dokunmaz.
## Aşama 2 ayrıntısı (ilk plan)
- Önce kimlik/collider/bileşen koruyan tek bir prefab ile "pilot" (örn. Kanepe), ss ile onay.
- Sonra gruplar halinde: salon, mutfak, banyo, çocuk odası, bahçe; her grup sonunda ilgili bölümler oynanır.
- Hafif eşyalar (kırlent, kova, ütü…) ayrı `SurukleEsya` olarak bağlanır.
- `OrtakMalzeme.Uygula` çalıştırılır; renk paleti uyumu kontrol edilir.
- Çıktı: Dünya 1'de primitif mobilya kalmaz.

## Aşama 3 — Kaza izi (bağımlılık: Aşama 2 değil, `CocukIzi`)
- `kaza_izi` FBX'leri bugünkü 12 türün izleriyle karşılaştırılır (ss ile); aynıysa değiştir, farklıysa tamamla.
- Zayıf türler (Kopuk, Çamur, Minder, Kırılma, Buhar, Sigorta, Kedi) önce iyileştirilir.
- Dünya 2/3 kaza türleri bu aşamada eklenir (`KazaHissi.Tur`, `PaylasimKarti.Baslik`).

## Aşama 4 — Oda şekilleri ve çeşitlilik (bağımlılık: Aşama 2)
- 6 oda × 4 şekil için kurucu kod; kör nokta kuralı (%0, `KAM 1`) test edilir.
- 1–40 bölüm için her bölümün şekli/düzeni/rengi önceden belirlenmiş "rastgele" tohumla seçilir (oynanış tutarlı kalsın).
- Çözülebilirlik: şekil değişince eşyalar odada yerinde ve görüş hattında mı; `SeviyeTest` ile hepsi açılır.
- Risk: büyük; bölümler 10'arlık paketlerle yapılır, her paket oynanır.

## Aşama 5 — Meta Ev (bağımlılık: Aşama 2 ve 4)
- Evim girişi, bahçe adası panoraması, Düzenle ekranı; doğa/dekor FBX'leri yalnız Evim açılınca yüklenir.
- Yıldız ekonomisi, oda şekli satın alma (10★/15★/20★), bildirimler, kartpostal.

## Aşama 6 — Dünya 2 ve 3 (en zor, bağımlılık: 2, 3, 4)
- Önce 5+5 yeni mekanik koda; sonra 80 bölüm 10'arlık paketlerle.
- Her dünya ayrı Addressables grubu; AAB boyutu ölçülür.
- Pencere manzaraları, gölge tiyatrosu, tablolar, sesler bağlanır.

## Her aşamada
- Küçük commit, gürültü (`ProjectSettings`, font, malzeme, Addressables) geri alınır.
- Yeni metinler Türkçe + İngilizce; öbür 9 dil `Gece_Yapilacaklar.md`'ye.
- Push yalnız kullanıcı isteyince.

### Aşama 3 ilerleme (2026-12-18)
- Kodla üretilen izler yerine `kaza_izi` FBX modelleri (`Resources/Karakter/KazaIzi/`) giydiriliyor; dosya yoksa kodlu yedek çalışır. Konum kemikte, yön çocuğun gövdesi gibi; malzemeler kopyalanır (Kaldir dosya malzemesini yok etmesin).
- Giydirilen ve oyunda görüntüyle doğrulananlar: Kopuk, Minder, Kedi (tüy), Abajur, Rulo, Yem, Krema (+ elde Ruj, Kırık parça: yerleşim ve temizlik doğrulandı).
- Yeni türler (`KazaHissi.Tur`): Abajur (kirilan lamba), Rulo (rulo), Yem (yem/yemlik/mama), Krema (kek/kekKasesi/kurabiye); başlıklar `PaylasimKarti.Baslik`'te, 9 dil çevirisi `Gece_Yapilacaklar.md`'de.
- Modeli olmayan Çamur, Buhar, Sigorta izleri kodlu kalır. Hediye fiyonk, kitap, çorap, yıldız halka, ter damlası modelleri hangi kazaya bağlanacağı (kimlik eşlemesi) belli olunca eklenecek.
- Dünya 2/3 kaza türleri (BoyaKovası, PatlakSimit, Kablo, Bant, Dondurma, Yosun/Yengeç, KumKovası, Fincan) Aşama 6'da, kazalar yazılırken eklenir; FBX'ler hazır.
