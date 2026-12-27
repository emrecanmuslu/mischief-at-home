# Mischief at Home — Proje Talimatları

Dikey ekranlı, 3D, bölüm bazlı mobil bulmaca oyunu; oda tavan köşesindeki ev kamerasından görülür. Çocuk bir yaramazlığa hazırlanır, oyuncu görünmez bir el olarak eşyalarla felaketi önler.

## Önce oku
- **`GDD.md`**: bütün tasarım kararlarının tek kaynağı. Yeni karar alınınca GDD güncellenir.
- **`Tasarim/Entegrasyon_Ana_Rehberi.md`**: kullanıcı onaylı tüm hazır 3B FBX (136 model), 2B görsel, ses, mağaza paketi, 24 oda kat planı ve entegrasyon kurallarının tek ana indeksidir. Yeni model/oda/mekanik entegrasyonundan önce mutlaka buraya bakılır.
- **`Tasarim/Entegrasyon_Yonergesi.md`**: hazır modelleri/planları oyuna alma sırası, kuralları ve bitiş kontrolü (Ana Rehberin tamamlayıcısı). Entegrasyon işine başlamadan önce okunur.
- Geliştirme adımları GDD **bölüm 16**'dadır; ⏳ işaretli adım şu anki adımdır.

## Ayrı proje
- Bu oyun **Muhtar'dan tamamen ayrıdır**. Muhtar'ın kuralları, kararları, hafıza notları ve tarzı buraya taşınmaz. Örnekler: low-poly yasağı, pastel yasağı, HDRP, köy, 1980'ler.
- Bu projenin bütün kayıtları bu klasörde tutulur: GDD, bu dosya, notlar.

## Çalışma şekli
- Kullanıcı kod yazmıyor; tasarımcı ve testçi o. Her mesaj, ara notlar ve iş sonu özetleri dahil, **Türkçe** yazılır.
- Kararlar soru-cevapla alınır (AskUserQuestion). Soru kendi başına anlaşılır yazılır, önerilen seçenek başta olur.
- İş küçük, oynanabilir adımlara bölünür. Her tamamlanan adımda **yerel Git commit** atılır. Uzak depo yok.
- **Yardımcı paket serbest** (kullanıcı kuralı 2026-12-13): kod tekrarını önleyen, işi hızlandıran her türlü yardımcı paket kullanılabilir. Şartlar: ücretsiz, ticari kullanıma açık lisans (MIT, Apache, Unity resmi, Asset Store ücretsiz), mobilde hafif. Her seferinde sorulmaz; ne eklendiği iş sonunda söylenir ve `Tasarim/Paketler.md`'ye yazılır. Ücretli ya da lisansı belirsiz paket için önce onay alınır.
- Tekerleği yeniden icat etme: bir ihtiyaç için önce projede, sonra hazır pakette çözüm aranır; yoksa yazılır.
- Gizli bilgi (API anahtarı vb.) asla commit edilmez.
- Bir mekanik değişince ona bağlı yerler de güncellenir: GDD, ipucu, eğitim, metinler, bölüm verisi.

## Oyun ilkeleri
- **Yaramazlık ufku (kullanıcı kuralı 2026-12-13):** bölüm tasarımında ufuk geniş tutulur; çocuk yaramazlığıyla ilgili akla gelebilecek her şey (güdüler, oda oda yaramazlıklar, evcil hayvanlar, özel günler, gerçek anne-baba çözümleri) değerlendirilir. Her bölüm tasarımından **önce** `Tasarim/Yaramazlik_Kutuphanesi.md` okunur, en az 10 aday fikir üzerinden düşünülür. Her bölümden ve her testten **sonra** öğrenilenler (yeni yaramazlık, güdü, çözüm kalıbı, test dersi) o dosyaya eklenir: Claude kendini bu konuda sürekli eğitir.
- Dikey ekran, tek elle oynanış. Dokunma ve sürükleme var; serbest dolaşım yok. **Joystick esnetildi (kullanıcı kararı 2026-12-15):** yalnız araç sürüşünde (robot süpürge) ekranın alt yarısına basılan yerde açılan tek başparmak **dinamik keçe joystick** kullanılır; ayrıca **keçe yakın-plan pop-up** pencereleri (makas, koli bandı, kadran, sıvı dolum) ve basılı tut-nişan al aletleri (saç kurutma, hortum) var. Dünya 1'in tek tasarım kaynağı kökteki `Dunya1_40Bolum_YeniPlan.md`.
- **Işık ↔ gece görüşü (kullanıcı kuralı 2026-12-27):** bölümde ışık geri gelince (şalter kalkar, oda lambası yanar, güneş doğar…) gece görüşü/karanlık kip HER ZAMAN kapanır; ışık kesilince (karartan kaza, sigorta, lamba söner) gece bölümünde yeniden açılır. Bölüm bölüm yama yapılmaz: ışığı değiştiren bileşen `BolumYoneticisi.IsiklariAc()` ya da `GeceIsik(bool)` çağırır (karartma `Karart()` bunu kendi yapar). Fener, gece lambası, gölge lambası gibi yerel ışıklar odayı aydınlatmaz, gece görüşünü kapatmaz.
- **Fiziksel iş mini oyunla (kullanıcı kuralı 2026-12-27):** oyuncunun fiziksel bir iş yaptığı etkileşimler (çevirmek, sıkmak, vidalamak, ayarlamak vb.) tek dokunuşla anında bitmez; her zaman mini oyunla (keçe yakın-plan pencere) oyuncu kendisi yapar: tık sesi, titreşim, direnç hissi ve bitişte açık bir geri bildirim. Örnek: kollu vanalar (`DokunEsya.kolluVana` → `KecePopUp` Vana kol görünümü), duvar saati (Kadran "saat"). Yeni mekanik bu kurala göre planlanır.
- Problem ilk bakışta anlaşılır. Yazı az, anlatım görsel (düşünce balonu, ikon, yüz ifadesi).
- Çocuğun kritik davranışları deterministiktir; yalnız süs hareketleri rastgeledir.
- **Gerçek fizik** (kullanıcı kuralı 2026-12-13): her nesne katıdır, içinden geçilmez. Küçük eşya ve oyuncaklar gerçek fizikle (Rigidbody) hareket eder; büyük mobilya sabit ama katıdır. Yeni eşya eklerken fiziği de kurulur: kütle, çarpıştırıcı, sekme, kırılganlık, gerekirse özel davranış (balon süzülür).
- **Ayak yere tam basar — EN ÖNEMLİ KURAL (kullanıcı kuralı 2026-12-21):** oyunda ayağı yere basan ve yürüyen her karakterin (çocuk, anne, baba, kedi ve öbür hayvanlar, ileride eklenecekler) ayakları zeminle gerçekçi temas kurar: basan ayak zeminde **kaymaz**, yerinde durur; adım boyu ve animasyon hızı gerçek hareket hızıyla örtüşür (yerinde yürüme/"moonwalk", buz üstünde kayma, ayağın zemine gömülmesi ya da havada kalması yok). Dönüş, kalkış, duruş, hızlanma/yavaşlama, ağır çekim ve oyun hızı değişince de geçerlidir. Yeni karakter, animasyon, hareket ya da hız değişikliği eklerken bu kural ölçülerek doğrulanır (basma anında ayak kemiğinin zemindeki kayması ölçülür).
- Yanlış hamle komik ve sevimli bir kazadır. Şiddet yok, çocuk asla gerçekten incinmez.
- Her mekanik planında şunlar ayrı ayrı düşünülür:
  - amaç ve oyuncu kararı
  - his (tepki, efekt, sarsıntı)
  - oda düzeni
  - arayüz ve ipucu
  - ses
  - kenar durumlar

- **Keşif ve bulmaca katmanı (kullanıcı kuralı 2026-12-13):** odalar yaşayan, kurcalanabilir yerlerdir: çekmece ve dolap kapakları açılır, minder/yastık/halı köşesi kaldırılır, kutular açılır; oyuncu "orada ne var?" diye arar. Kaçış odası (escape room) mantığı yaramazlığa uyarlanır: bulunan anahtar kilide sürüklenir, bir yerde görülen kod duvardaki/kasadaki tuş takımına girilir, tıklanan şey büyük panel (yakın görünüm) olarak açılır. Brain Test türü ters köşe çözümler de (şalteri indir, kumandayla çizgi filmi aç, takas et) düşünülür. Hepsi 3B'ye uygun, dokunmatikte kolay olmalı. Claude her bölüm tasarımında ve mevcut bölümleri gözden geçirirken bu bakış açısıyla **kendisi öneri sunar**; ayrıntılar ve fikir havuzu `Tasarim/Yaramazlik_Kutuphanesi.md` bölüm 6'da.

## Teknik
- Unity **6000.3.28f1**, **URP** (Mobile ve PC işleme ayarları), Input System. Hedef Android; deneme sürümü önce editörde dikey pencerede oynanır.
- Bölümler tek oyun sahnesinde, `ScriptableObject` bölüm verisiyle kurulur; bölüm başına ayrı sahne kurulmaz.
- **Performans:** düşük ve orta seviye telefon.
  - Az ışık, statik oda birleştirme.
  - Gereksiz Update, animasyon ve fizik yok.
  - Sık sorgular önbelleğe alınır.
- Dünya sesleri kaynağından gelir (3B); arayüz sesleri ve müzik 2B.
- **Dil:** ekranda görünen her metin `Dil.T("anahtar", "Türkçe")` / `Dil.F(...)` / `Metin("anahtar", "Türkçe")` ile yazılır, koda çıplak metin gömülmez. Diller: 11 dil (`tr, en, de, ru, zh-Hans, es, fr, id, ja, ko, pt-BR`). Yeni metin eklenince `python -I Araclar/Dil/dil_cikar.py` çalıştırılır, İngilizcesi `Araclar/Dil/en_ceviri.py` içine yazılıp çalıştırılır; **diğer diller için çevirisi bekleyen yeni anahtarlar mutlaka kökteki `Gece_Yapilacaklar.md` dosyasına eklenir** (kullanıcı kararı 2026-12-18).
- MCP for Unity (CoplayDev) bu projede de kurulu. Unity açıkken **Window → MCP for Unity → Start Server**.

## Varlıklar
- Ücretsiz ve ticari kullanıma açık: **CC0, CC-BY**. CC-BY olanlar `CREDITS.md`'ye yazılır. NC ve ND asla kullanılmaz.
- Mixamo animasyonları kullanılabilir.
- Seçenekler kullanıcıya sunulur, seçimi kullanıcı yapar.
- Tarz: stilize sevimli aile, sade low-poly oda ve eşyalar, pastel ortam, etkileşimli eşyalar canlı renkte.
- Arayüzde hiçbir yazı panel dışına taşmaz.
- **Önce oran-orantı** (kullanıcı kuralı 2026-12-13): odaya eklenen her nesnenin ölçüsü önce gerçek dünyaya göre hesaplanır (1 birim = 1 metre, çocuk 1,05 m), sonra model o ölçüye getirilir. Ölçü tablosu GDD'de "Ölçek" başlığında; yeni nesne eklenince tabloya da yazılır. Oynanış için büyütme gerekiyorsa (küçük eşya ekranda okunmuyor vb.) bu ayrıca düşünülüp tabloya not edilir.
- **Her etkileşimin sesi olur** (kullanıcı kuralı 2026-12-15): oyuncunun yaptığı her etkileşim (alma, bırakma, sürükleme, itme, açma/kapama, çalıştırma, kullanma, çarpma, düşme) ve eşyanın kendi çalışması (motor, fırça, su, tıkırtı) sesle duyulur. Yeni eşya ya da mekanik eklenirken sesi de aynı işte eklenir; sessiz etkileşim bırakılmaz. Ses eski usul, akustik ve sevimli olur, eşyanın yerinden 3B çalar.
- **Etkileşimli eşya basit model olmaz** (kullanıcı kuralı 2026-12-15): oyuncunun dokunduğu, sürüklediği ya da kullandığı her eşya (robot süpürge, ıslak mendil vb.) kutu/silindir birleşimi gibi kaba bir yer tutucu olarak kalmaz; gerçek biçimine benzeyen, ayrıntılı ve sevimli bir modelle yapılır (Blender'da üretilir ya da ücretsiz model bulunur). Model oyuna konmadan önce kullanıcıya gösterilir. Kullanıcının istediği model işi başka işlerin arkasına atılmaz.
- **Modeller yeniden kullanılır** (kullanıcı kuralı 2026-12-13): projeye giren her model (eşya, mobilya, karakter, oda parçası) bir kez hazırlanır ve **prefab** olarak ortak kütüphanede durur (`Assets/_Oyun/Prefablar/<Tür>/`). Bölümler ve sahneler bu prefabları yerleştirir; aynı modelin kopyası, sahneye özel düzenlenmiş eşi ya da bölüm başına ayrı hazırlığı yapılmaz. Bölüme özgü fark (renk, konum, davranış) bölüm verisinde ya da bileşen ayarında tutulur.
- **Yeni kaza türü = yeni çocuk izi (kullanıcı kuralı 2026-12-16):** `KazaHissi.Tur`'a yeni tür eklenince `CocukIzi.Uygula`'ya o türün çocuk üstündeki gerçekçi/komik izi ve `PaylasimKarti.Baslik`'a paylaşım başlığı da eklenir; iz kullanıcıya ss ile onaylatılır.
- **Primitif mobilya yasağı, kaldırılabilir eşya ayrımı & doku bütünlüğü (kullanıcı kuralı 2026-12-17):** Oyunda artık hiçbir mobilya küp/primitif prefab olarak kullanılmaz; tümü `Araclar/Blender/` altındaki ayrı parçalı FBX'lerle kurulur (`Tasarim/Entegrasyon_Ana_Rehberi.md`). Mobilya üzerindeki hiçbir hafif eşya (kırlent, yastık, kesme tahtası, kova, ütü vb.) gövdeye birleşik olmaz; parmakla kaldırılabilmesi için ayrı alt nesne/prefab tutulur. Tüm oyun eşyalarının shader, pürüzlülük ve pastel-keçe renk paleti birbirine uyumlu tutulur.
