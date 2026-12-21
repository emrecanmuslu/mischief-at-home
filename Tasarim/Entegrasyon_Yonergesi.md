# Entegrasyon Yönergesi — hazır modelleri ve planları oyuna alma (2026-12-18)

> Bu yönerge `Entegrasyon_Ana_Rehberi.md` (ne nerede) dosyasının tamamlayıcısıdır: **nasıl, hangi sırayla, hangi kontrolle** sorusunu yanıtlar. Entegrasyona başlayan yapay zekâ önce `CLAUDE.md`, sonra bunu, sonra Ana Rehberi okur.

## 1. Altın kurallar
1. **Prefablar elle düzenlenmez.** Sahneler ve prefablar `Kod/Editor/SahneKurucu.*` ile üretiliyor (örn. `SahneKurucu.Model.cs` FBX'i içe aktarıp prefaba çeviriyor). Elle yapılan değişiklik bir sonraki üretimde silinir. Değişiklik kurucu koda yazılır, menüden çalıştırılır.
2. **Kimlik (`kimlik`) değişmez.** Bölüm verisi ve kayıt dosyaları eşyayı kimliğiyle bulur. Primitif prefab yeni FBX ile değişirken adı, kimliği, collider'ı ve etkileşim bileşenleri (`SurukleEsya`, `Etkilesimli`…) korunur; yalnız görsel mesh değişir.
3. **Malzeme ortak aileden gelir.** FBX malzemeleri `OrtakMalzeme.Uygula` (mat, keçeye yakın, metal yok; su, cam ve göz hariç) ile uyumlanır. Ana Rehberdeki pürüzlülük aralıkları yalnız hedeftir; geçerli olan `OrtakMalzeme` değerleridir. Yeni özel shader yazılmaz.
4. **Hafif eşya ayrı nesnedir.** Kırlent, yastık, kova, ütü vb. mobilyaya birleşik olmaz; FBX'te ayrı alt nesne olarak gelir, gerekiyorsa ayrı prefab ve `SurukleEsya` olur. Birleşik gelen bir parça bulunursa Blender kaynağında ayrılır (kaynak betik `Araclar/Blender/` altında).
5. **Performans:** mobil bütçe. Yeni model hacmi için önce toplam FBX boyutu ve üçgen sayısı ölçülür; mod/dünya varlıkları yalnız o dünyada yüklenir (Addressables grubu). Görünmeyen şeye animasyon, ışık, fizik konmaz.
6. **Yeni metin = 11 dil.** `Dil.T/F` ile yazılır, `dil_cikar.py` çalıştırılır, İngilizce elle eklenir, öbür 9 dil için anahtarlar kökteki `Gece_Yapilacaklar.md` dosyasına yazılır (kullanıcı kararı 2026-12-18).
7. **Yeni kaza türü = yeni çocuk izi** (`CocukIzi.Uygula` + `PaylasimKarti.Baslik`), iz ekran görüntüsüyle onaylatılır.
8. **Her görsel adım tek ekran görüntüsüyle doğrulanır**; "güzel değil" diyip bırakılmaz. Görüntüler iş bitince silinir.

## 2. Aşamalar (bu sırayla; ayrıntılı iş planı `Entegrasyon_Is_Plani.md`)
- **A. Hazırlık (1 oturum):** 136 FBX'in gerçek sayısı, toplam boyutu, üçgen sayısı ve doku durumu ölçülür; rapor yazılır. Ana Rehberdeki sayılarla klasör içerikleri tutuyor mu bakılır (örn. `kaza_izi` klasöründe 30 dosya var, rehber 25 diyor; bazıları önizleme olabilir). Bir sapma varsa kullanıcıya bildirilir.
- **B. Mobilya yenileme (`mobilya_yenileme/` + `oda_yapilari/`):** `SahneKurucu.Model` hattı üzerinden, Ana Rehber §2 eşleşme tablosuyla (`Oda_Sekilleri…` §7.1). Küçük gruplar halinde: değiştir → bölüm 1, 12, 26 gibi kritik odaları oyna → ss → commit. Tüm bölümlerin kurulumu hata vermeden açılmalı (`SeviyeTest` ile bölüm bölüm).
- **C. Oda şekilleri (A/B/C/D):** 1–40 bölümlerde rastgele çeşitlilik (§4 madde 2); Meta Ev'de yıldızla açılır. `odaSiniri` (5×5) korunur; şekil/düzen/renk değişir.
- **D. Meta Ev:** `Meta_Ev_Plani.md` fazları sırasıyla. Doğa ve dekor FBX'leri (`meta_ev`, `meta_ev_dekor`) yalnız Evim açılınca yüklenir. Ana menü yalnız görüntüler.
- **E. Kaza izi FBX'leri:** önce aşağıdaki açık karar verilir (§4).
- **F. Dünya 2 ve 3 (41–120):** her dünya ayrı Addressables grubu. Önce 5 yeni mekanik koda, sonra bölümler 10'arlık paketlerle. Her paket: kurulum + oyun testi + commit.
- **G. 2B ve ses:** simgeler `Simgeler/` standardına, sesler mono ogg'a çevrilip 3B kaynaklara bağlanır. Logo ve mağaza görselleri yalnız Ana Rehberdeki yola göre kullanılır.

## 3. Her adımda bitiş kontrolü
- Konsolda hata/uyarı yok; ilgili bölümler açılıp en az bir kez oynanıyor.
- Etkileşim (sürükleme, dokunma, kaza) eski haliyle çalışıyor; kamera görüş hattında yeni model delik açmıyor.
- **İçinden dışarısı görünmüyor (2026-12-21):** ağzı açık kap, boru, abajur, yelken, bez gibi yeni modelde `Yaramaz/Denetim/Açık kap iç yüz taraması` çalıştırılır (`Loglar/IcYuzDenetimi.txt`; "birlesik" %1 üstü sorun). Tek yüzlü açık kabuğa üreticide `kalinlastir(...)` ile iç kabuk/kalınlık, açık boru ucuna `uclari_kapat(...)` verilir (`dunya2/uret_d2_parti1.py`); çift yüzlü malzeme yalnız gerçekten ince kâğıt/kumaşta düşünülür.
- `ProjectSettings`, yazı tipi, Addressables ve malzeme gürültüsü geri alınır (`git checkout -- ProjectSettings`); yalnız bilerek değişen dosyalar commit'lenir. Commit mesajı sonu: boş satır + `Co-Authored-By: ...`.
- GDD, CLAUDE.md ve ilgili plan güncellenir; push yalnız kullanıcı söyleyince.

## 4. Alınan kararlar (kullanıcı, 2026-12-18)
1. **Kaza izi:** `kaza_izi/` FBX'leri bugünkü `CocukIzi` ile aynı işi yapıyorsa (aynı tür, aynı nesne) FBX ile değiştirilir; farklıysa mevcut iz tamamlanır. Karşılaştırma tür tür, ekran görüntüsüyle yapılır.
2. **Oda şekilleri (A/B/C/D) ve çeşitlilik:** her oda tipinin (salon, mutfak, banyo, çocuk odası, bahçe…) A/B/C/D şekilleri hazır. 1–40 bölümlerde bölümler birbirini tekrar etmesin diye şekil, oda düzeni ve renk bölüm başına **rastgele (sabit tohumla, her açılışta aynı) seçilir**. Kurallar: %0 kör nokta (`KAM 1`), duvara yaslı mobilya dik açıda, 3 katmanlı yerleşim (`Oda_Sekilleri_ve_Yerlesim_Sistemi.md` §1–§5), renk yalnız onaylı paletten. Her bölüm seçimden sonra çözülebilir ve görünür olmalı (`SeviyeTest`).
3. **Dünya 2 ve 3 aynı sürümde çıkar.** Sıra ve bağımlılıklar `Tasarim/Entegrasyon_Is_Plani.md` dosyasındadır (kolaydan zora).
4. **Çeviri:** yeni metin Türkçe + İngilizce yazılır, öbür 9 dil kökteki `Gece_Yapilacaklar.md` dosyasına eklenir; kullanıcı "gece işlerini yap" deyince toplu çevrilir.
5. **Uygulama ikonu değişmez:** mevcut ikon kalır, `AppIcon_1024.png` oyuna alınmaz.

## 5. Yasaklar
- Primitif (küp/silindir) mobilya ya da etkileşimli eşya eklemek; hiçbir şey disk olarak modellenmez.
- Prefabı elle çoğaltmak; modelin bölüme özel kopyasını yapmak.
- Onaysız paket kurmak/kaldırmak; gizli bilgi commit'lemek.
- Çevrilmiş metni karşılaştırmak; yazıyı panel dışına taşırmak.
