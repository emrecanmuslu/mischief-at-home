# Öneriler değerlendirmesi — kararlar (2026-12-16)

Kaynak: `oneriler.txt` (kullanıcı notları + değerlendirme stüdyosu, genel 69/100). Kararlar soru-cevapla alındı.

## Doğrulanan durum (kodda bakıldı)
- Fontlar 36 MB: zh 17,3 · ja 8,8 · ko 8,8 · ru 2,2 MB (CJK+RU ≈ 35 MB).
- Resources/Bolumler: 61 asset, 40 kullanılıyor, 21 kullanılmıyor (toplam ~1 MB; boyut değil düzen sorunu):
  Bolum05 Bolum06 Bolum09 Bolum10 Sv04 Sv06 Sv07 Sv13 Sv14 Sv15 Sv19 Sv22 Sv27 Sv28 Sv29 Sv30 Sv31 Sv35 Sv36 Sv37 Yn36_Sut
- Analiz.cs yalnız 3 olay: level_start, level_end, kaza.
- Reklam.cs: yaş ekranı yok; kişiselleştirilmiş, "çocuğa yönelik değil", en çok T reyting.
- Ağır modeller (üçgen): Çocuk 37,7k · Anne 27,9k · Ağaç 21,4k · Ayı 20,5k · Yumak 15k · BüyükSaksı 14,1k · ŞekerSepeti 13k · Akvaryum 12,5k · Baba 11k · Kek 10,8k · HortumMakara 10,5k · IslakMendil 10,2k.

## Kararlar
1. **Yaş kitlesi: karma kitle + tarafsız yaş ekranı.** İlk açılışta doğum yılı sorusu (yönlendirmesiz). 13 yaş altı → kişiselleştirilmemiş, çocuğa uygun reklam (TFUA/G reyting); 13+ → bugünkü gibi. Gerçek hedef kitle 18–45 yetişkin (Brain Test / Tricky Story kitlesi).
2. **Meta: aile evi + albüm.** Ana ekranda bize ait **boş bir oda**; yıldızlarla eşya alınıp oda süslenir (yerleştirme mekaniği geliştirilecek). Kaza fotoğrafları albümde toplanır, her 10 fotoğrafta süs/rozet. 40 seviyeyle sınırlı kalınmayacak, yeni bölümler eklenecek. **Önce ayrıntılı tasarım ve plan, sonra yapım** (birlikte karar verilecek).
3. **Ödüllü reklam yerleşimleri (hepsi isteğe bağlı):**
   - Kazada / süre dolunca "Devam et (+10 sn)".
   - Aynı seviyede 3+ kazadan sonra "Reklam izle, seviyeyi geç".
   - Yıldız sandığında "2 katı al".
   - Başlangıç paketi daha erken görünür (ilk kez ipucu bitince ya da 8. seviye sonrası aynı gün).
4. **Mediation: soft launch sonrası.** Şimdilik tek AdMob. Ölçüt: günlük ~5–10 bin oyuncu ve anlamlı reklam geliri → AppLovin MAX ya da LevelPlay'e geçiş (eCPM genelde %20–40 artar). Şimdiden: Reklam.cs ağdan bağımsız bir ara katmana çevrilir, geçiş kolay olsun.

5. **Boyut: mağaza paketleri.** CJK + RU fontları (~35 MB) dil seçilince indirilir: Android Play Asset Delivery, iOS On-Demand Resources (Google/Apple ücretsiz barındırır). Unity Addressables paketi gerekir → **kurmadan önce ayrıca onay**. Öbür büyük ve herkesin kullanmadığı dosyalar da taranıp aynı yola alınır.
6. **Mimari: yeni bölümlerden önce.** BolumYoneticisi / OyunAkisi sorumluluklarına göre bölünür (OdaKurucu, DurumMakinesi, Ekonomi, Ekranlar…); 41+ seviyeler için editörde düzenlenebilir seviye biçimi kurulur. Eski 40 seviye olduğu gibi çalışır.
7. **Bulut kayıt: soft launch'tan önce.** Android Play Games Kayıtlı Oyunlar, iOS iCloud anahtar-değer; tek JSON yedek, çakışmada daha ileri ilerleme kazanır. Satın alınan ipucu zaten RevenueCat ile korunuyor.
8. **Mikro hikâyeler: evet.** Bölüm geçişlerinde (Günaydın → Öğle Telaşı → Misafir Geliyor → Bahçe Günü → Uyku Vakti) 2–3 karelik yazısız keçe kartpostal, dokununca geçer.

9. **Pop-up aletleri: keçe sprite.** Makas, koli bandı, kadran, sürahi, vana, silme penceresi: Blender'da keçe dokulu modellenip 2B görsele alınır; her alet için 2–3 seçenek, kullanıcı seçer. Mekanik kod değişmez.
10. **Görsel bütünlük: ortak malzeme geçişi.** Bütün karakter ve eşyalara aynı mat, keçeye yakın pürüzlülük, ortak sıcak palet, aynı ışık. Hâlâ kutu olan kaba eşyalar listelenip Blender'da yeniden yapılır. Önce/sonra ekran görüntüsüyle onay.
11. **Analitik: hepsi.** hint_used, rewarded_offer, rewarded_complete, interstitial_shown, shop_opened, iap_click, iap_success + seviye terk, sandık, takvim olayları. Kişisel veri yok.
12. **Çeviri gözden geçirme: şimdilik yok.** Soft launch verisine göre bakılır.

## Zaten kararlaştırılmış (kullanıcı notu)
- Açılış videosu kaldırılır (2,8 MB mp4): logo alttan yukarı yumuşak geçişle gelir, aynı ses efekti çalar (~1,5–2 sn).
- Boyutu büyüten, herkesin kullanmadığı dosyalar (CJK/RU fontları vb.) tespit edilip indirilebilir yapılacak.
- Ağır modeller (Çocuk ~12–15k hedef) ve öbür ağır modeller sadeleştirilecek.
- Yapı 250+ bölüme dayanacak biçimde bölünecek (BolumYoneticisi / OyunAkisi / SahneKurucu).

## İş sırası (karar)
1. **Kısa işler:** açılış logosu (mp4 kalkar), analitik olayları, yaş ekranı + 13 altı reklam ayarı, 4 ödüllü reklam/teklif yerleşimi, kullanılmayan 21 bölümü arşive taşıma, ağır modelleri sadeleştirme.
2. **Meta odası:** kullanıcıyla soru-cevapla tasarım ve plan (oda, eşya alma, yerleştirme mekaniği, albüm).
3. **Büyük işler:** mimari bölme + seviye düzenleyici, font paketleri (Addressables onayı), bulut kayıt, Reklam.cs ara katmanı.
4. **Görsel:** pop-up keçe sprite'ları, ortak malzeme geçişi, mikro hikâye kartpostalları.

## Durum (2026-12-26, kodda bakıldı)
- ✅ 1 Yaş ekranı: `YasKapisi` (13 altı kişiselleştirilmemiş reklam, ebeveyn kapısı).
- ✅ 2 Meta: Evim (Meta Ev, `OyunAkisi.Ev*`, oda/eşya/şekil/duvar kâğıdı) ve Yaramazlık albümü (`OyunAkisi.Album`).
- ✅ 3 Ödüllü yerleşimler: devam/ek süre, seviyeyi geç, sandık 2 katı kodda var (`OyunAkisi.Bitis/Kaza/Gunluk`).
- ✅ 4 Reklam ara katmanı: `ReklamAgi` (mediation soft launch sonrası, karar aynı).
- ✅ 5 Boyut: CJK+RU fontları Android Play Asset Delivery, iOS On-Demand Resources (`DilFontPaketi`); bölüm varlıkları Addressables (`BolumPaket`).
- ◐ 6 Mimari: BolumYoneticisi/OyunAkisi kısmi sınıflara bölündü, seviyeler JSON ile düzenlenebiliyor (`SeviyeMetni`, `SeviyeMetinleri/*.json`); ayrı OdaKurucu/DurumMakinesi sınıfı yok.
- ✅ 7 Bulut kayıt: `BulutKayit` (Play Games / iCloud).
- ? 8 Mikro hikâye kartpostalları: kodda bölüm geçişi kartpostalı bulunamadı (Evim kartpostalı ayrı şey) — durumu kullanıcıyla netleştirilecek.
- ? 9 Pop-up keçe sprite'ları: doğrulanmadı.
- ✅ 10 Ortak malzeme: `Yaramaz/Görsel/Ortak malzemeyi uygula`.
- ✅ 11 Analitik: hint_used, rewarded_offer/complete, interstitial_shown, shop_opened, iap_click/success, seviye terk (`Analiz`).
- ✅ Açılış videosu kaldırıldı (projede .mp4 yok). Kullanılmayan bölümler `Assets/_Oyun/Arsiv`'e taşındı; oyunda 120 bölüm var.
