# Mekanik çeşitlendirme planı — 62–120 (taslak, 2026-12-28)

Kullanıcı kararı: "Çeşitle + kopyaları değiştir". Fiziksel iş her zaman mini oyun. Çeşit = aynı mekaniğin farklı oynanışı; ortak pencerede `tur=` ayarıyla seçilir (pompa `tur=el|bisiklet` gibi), bölüm verisi yalnız durum satırında değişir.

Not: anahtar-kilit (`B3_KapiKilidi.cs`) ve koku+vantilatör (`KokuBulutu.cs`) şu an tek sürükle-bırak; planda mini oyuna çevriliyor.

## 1) Çeşitler (M = mevcut)
- **Anahtar-kilit:** K1 Çevir-Kilitle (dişlerin oturduğu açıyı bul, çeyrek tur çevir; zorlarsan sıkışır) · K2 Anahtar Destesi (3–4 benzer anahtardan silüete uyanı seç; yanlışı tıkırdar, çocuğu çeker) · K3 Sıkışık Kilit (ritimle ileri-geri oynat, mandalı kurtar; hızlı zorlarsan takılır)
- **Pompa:** M P1 el · M P2 bisiklet · P3 Ayak Körüğü (iki başparmak sırayla sol-sağ; ritim bozulursa hava kaçar) · P4 Elektrikli (kısa kısa basılı tut; uzun basarsan motor ısınıp durur)
- **Fermuar:** M F1 · F2 Çift Kızak (iki baş iki parmakla aynı anda, ortada buluşur) · F3 Çıtçıt Sırası (4–5 çıtçıtı numara sırasıyla bastır)
- **Dedektör:** M D1 · D2 Fırça Kazısı (kumu katman katman fırçala; hızlı kazarsan kırılır/gömülür) · D3 Mıknatıslı Olta (ipi yavaşça indir, metali çek; sallarsan düşer)
- **Tıpa+su:** M T1 · T2 Seviye Tut (musluğu açıp kısarak suyu çizgide tut) · T3 Sifon (hortumu yukarı-aşağı çekip em; ritim kaçarsa hava girer)
- **Frekans:** M R1 · R2 İnce+Kaba Ayar (iki düğme: sıklık + yükseklik) · R3 Anten Çevir (önce paraziti azalt, sonra kanalı tut)
- **Denge:** M B1 · B2 Taşıyarak Denge (tepsiyi eğimli/engelli yolda götür) · B3 Tek Tek İndir (kuleden parçaları sırayla al; her alışta salınım artar)
- **Buhar silme:** M S1 · S2 Çekpas Şeridi (düz şeritler; açı bozulursa damla geri akar) · S3 Sprey+Ovala (önce sık, sonra dairesel ovala; kuru silmek iz bırakır)
- **Fiş:** M E1 · E2 Dolaşık Çöz (üst üste kabloları ayır, sonra doğru fişi çek) · E3 Zamanlayıcı Halkası (dişleri basıp "kapalı" dilimini kur)
- **Koku+vantilatör:** (V1 yuvaya koy, kalkıyor) · V2 Başı Çevir (vantilatör başını sürükle, koku eğrisini çocuğa yönelt, engelleri dolaş) · V3 Yelpaze (ritimle salla, koku topaklarını it) · V4 Hız Kademesi (1-2-3; fazlası dağıtır, azı ulaştırmaz)
- **Hortum:** M H1 · H2 Basınç Tetiği (sıktıkça menzil; fazlası saçar) · H3 Sulama Kabı (sınırlı suyu eğerek dök; boşalınca doldur)

## 2) Dağılım (yalnız değişen adımlar; kalın = mekanik değişiyor)
62 çan / H2 / **pompa yolu → Kurma (kurmalı oyuncak)** · 63 S2 → kadran · 64 makas → P3 → F2 · 65 V2 → F1 → V3 · 66 S3 → kayıt → K1 · 68 vida → E2 · 70 vida → F3 · 72 tahta → E3 → P4 · 75 dolum → V4 · 79 fener → vida → E2 · 80 F2 → kayıt → K2 → P1 → V2 · 81 T1 → K1 · 82 **makas → Kurma (limon sıkacağı)** → dolum · 88 T2 → K2 → D2 → R2 · 89 tıpa → H2 · 91 kumbara → K1 · 92 D3 → **anahtar → Kadran şifreli kilit** · 93 B2 → V3 · 94 D2 → H3 → ver · 95 **yeni** · 96 B3 → ayna → R2 · 98 kayıt → K1 → F3 · 100 R3 → H2 · 101 S2 → T1 → K2 · 102 E3 → P3 → ver · 103 D1 → kumbara (**anahtar kalkar**, kumbaradan pencere pimi) · 104 ayna → tıpa+H3 → K3 → D3 · 105 **yeni** · 107 kumbara → vana (**anahtar kalkar**, kumbaradan vana kolu) · 108 **dedektör+anahtar → Sürgü (CatiKapagi, antre)** → F2 · 109 H2 → ayna · 110 dolum → B3 · 111 E2 → T2 → ver · 112 makas → B2 → D2 → R2 · 114 **yeni** → R1 · 116 fener → D3 → pil · 118 **yeni** → K1 → V4 · 119 **yeni** → T3 → ver · 120 B2 → D2 (tıpasız) → K2 → gölge → R3

## 3) Kopyalar için yeni mekanik
- **95 HamurPanik:** peçete kalır; süpürge → **Oklava** (yeni mini oyun: hamur parçalarını tek topa yuvarla, hızlı gidersen dağılır); cam → **Kadran fırın zamanlayıcısı**.
- **114 UyuyanBuyukanne:** ördek-sandık → **Kadran guguklu saat** (gece yarısı ötmeden yelkovanı geri çevir); radyo R1 kalır.
- **82 LimonataTezgah:** makas → **Kurma limon sıkacağı** (tur sayısı ekşilik bandında); sebil kalır.
- **105 RecelDenge:** koku → **Sepet yakalama** (kayan kavanozu sepetle yakala).
- **119 ilk yarı:** ayna surat → **Gölge lambası** (havluyla deniz canavarı gölgesi); kadran → **CatiKapagi makine kapağı sürgüsü**.
- **62 pompa yolu:** **Kurma** (kurmalı oyuncağı balkonda yürüt).
- **118:** tıpa+vana → **Vida kavanoz kapağı** (anahtar kurabiye kavanozunda) → K1 → V4.
- **120:** tıpa/vana çıkar; D2 anahtarı doğrudan bulur.

## 4) İş yükü
24 yeni çeşit + 1 yeni mini oyun (Oklava) + 7 mevcut pencerenin yeni görünümü; 39 bölümün verisi değişir. Sıra: 62–80 → 81–100 → 101–120. 41–61'de de koku (47, 54, 61) ve anahtar (43) tek sürükleme; kapsam dışı, sonra bakılır.

## Durum (2026-12-28, proje duraklatıldı — kullanıcı Muhtar'a geçti)
- 62–80 (`3279f894`) ve 81–100 (`d0855c7a`) uygulandı; joystick/zımpara/priz/S64 çadır düzeltmeleri de yapıldı. Hepsi push edildi.
- TestFlight 1.0.0 (37) yüklendi (etiket ios-xcode-26, koşu 52342454727). Kullanıcı 62–100'ü cihazda test edecek.
- Sıradaki: kullanıcı "devam" deyince 101–120 (bu planın 3. kısmı).
- Açık karar: yanlış fiş yalnız uyarsın mı (şu an `yanlisFis` kazası, 9 bölüm)?
- Kapsam dışı, sonra: 41–61'deki tek sürüklemeli koku (47, 54, 61) ve anahtar (43).
- Bakılacak: S8 priz kapağı oturuşu (test aracında 0,77 m süzülme görüldü); 82/94'te yeni eşyalar açılış kadrajında görünmüyor.
- Not: Nisan 2027'den itibaren App Store yüklemesi iOS 27 SDK / Xcode 27 istiyor; iş akışı güncellenmeli. GitHub macOS arm64 kapasitesi doluysa `-f makine=macos-15-intel` işe yaradı.

## Durum (2026-12-30) — Google Play
- Kapalı test Alpha'ya sürüm 8 (1.0.0) yüklendi ve incelemeye gönderildi; tacirlik beyanı (uygulama düzeyi: Evet) kaydedildi.
- **Üretime başvuru GÖNDERİLDİ (2026-12-30)**, inceleniyor; sonuç hesap sahibine e-postayla gelir. Sürüm 8 kapalı testte yayınlandı (30 Aralık). Onay gelince: sürüm 8 "Sürümü yükselt" ile üretime, aşamalı sunum. Cevaplar: `Tasarim/Konsol/08_Play_Uretim_Basvurusu.md`.
- 60–71 bulgu düzeltmeleri yapıldı (c6746f83 dahil); kullanıcı Unity'de 64'ten sonrasını test ediyor.

## Durum (2026-12-31)
- S80 düğmeleri ve gece görüşü rozeti düzeldi; kedi kaydı yeniden yapıldı (NavMesh yürüyüş, ağızda taşıma, yer/eylem çeşidi; S18/40/60/66/80/98), kayıt sırasında gürültü kartı ve sayaç gizli.
- Kova bölümleri (81/88/118/119/120): klozet vanası yerine duvar musluğu `D3_DuvarMuslugu` (su ağızdan kovaya akar); tıpasız açılıp açık kalan musluk tıpa takılınca kovayı doldurur (S88 seviye penceresinde musluk geri kapanır). 88/118/120'de kova + anahtar duvara 10 cm yaklaştı.
- Bölüm başı: görev kartı ortada açılır, kamera turu arkada oynar, ≥1,5 sn sonra yukarı kayar ve oyun başlar; kayıt bundan sonra oynar.
