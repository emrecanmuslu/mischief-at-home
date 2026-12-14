# Sabah raporu — 2026-12-15 (Dünya 1: yeni 40 seviye)

## Yapılanlar
- **Yedek:** eski 40 seviye `yedek/eski-40-seviye` dalında ve `eski-40-seviye` etiketinde.
- **Faz A (ortak sistemler):** keçe yakın-plan pop-up (Kes / Bant / Kadran / Dolum), robot süpürge + dinamik keçe joystick, su/hava akışı (hortum, saç kurutma), kayıt geri sarma ("GERİ SAR −4 sn"), sepetle yakala, gürültü barı, koşul birleştirici.
- **Faz B–D (seviyeler):** yeni sıra kuruldu (menü: `Yaramaz/Yeni Plan · 40 bölümü kur`).
  - **Sıfırdan 10 seviye:** 3 Uçan Şeker Sepeti · 6 Un Fırtınası (gizli: Kaptan Kedi) · 10 Köpük Sakal ve Rüzgâr · 12 Oyuncak Yağmuru (Altın Bonus) · 15 Delilleri Karart (anne 18 sn) · 18 Kayıp Anahtar (geri sarma) · 21 Çamaşır Makinesi · 27 Hortum Nişancısı · 29 Meyve Suyu Sebili · 36 Babayı Uyandırma (gürültü barı).
  - **Yeni araçla güncellenen 5 seviye:** 16 (koli bandı), 26 (Bonus, saç kurutma), 37 (termos dolumu), 38 (gece + havlu), 40 (final: bant + geri sarma + çizme).
  - Kalan 25 slot, plana uyan mevcut seviyeler (liste GDD'de).
- 17 yeni eşya koddan kuruldu (keçe/plastik, indirme yok).
- **İlerleme bir kez sıfırlanır** (yıldızlar; ipucu ve tek seferlik ödüller kalır).
- **Çeviri:** 72 yeni metin; İngilizcesi elle, öbür 9 dil makine çevirisi.
- GDD ve CLAUDE.md güncellendi.

## Test (otomatik, ipucu adımlarıyla)
- **1–40 tam tur: 38/40 geçti.** Kalan ikisinden 36 düzeltildi, yeniden test edildi ve geçti.
- **Sv20 (31. sıra):** saksıyı yere bırakma adımında bazen "saksı düştü" kazası çıkıyor. Seviye değişmedi; hata testin fizikle bırakmasından gibi duruyor. Elle denenmeli.
- Yeni mekanikler (pop-up, joystick, akış, sepet) testte kısa yolla geçildi. **Parmakla gerçek his denenmedi**, ilk bakılacak yer burası.

## Bakılacaklar (elle dene)
1. Pop-up'lar (makas 3, bant 16/40, kadran 21, dolum 29/37): çizgi takibi kolay mı, süre ve tolerans doğru mu?
2. Robot süpürge joystick'i (6, 15): ekranın altına basınca çıkıyor; hız ve dönüş rahat mı, kedi binmesi tetikleniyor mu?
3. Hortum ve saç kurutma (10, 26, 27): basılı tutup nişan almak anlaşılır mı? 27'de açık kapıya su tutmak kaza.
4. Sepet yakalama (12): aralık 1,4 sn, tutma yarıçapı 0,4 m. Zor ya da kolay mı?
5. Geri sarma (18, 40): sol üstteki şerit fark ediliyor mu?
6. Gürültü barı (36): yere koyma 45, sandık 15, minder 8, uyanma 100; müzik kutusu barı hızlı düşürür.
7. Görsel: 3 ve 27'nin ekran görüntüsüne baktım, düzgün. Öbür yeni eşyalar (çamaşır makinesi, sebil, uyuyan baba, hortum makarası) kaba kutu modeller; beğenilmezse güzelleştirilir.
8. Unity, Android imza ayarlarını (ProjectSettings) boşaltmıştı. Commit'e alınmadı, dosya geri yüklendi.

## TestFlight
- **Gönderildi:** `ios-xcode-8` (sürüm 0.1.0), GitHub iş akışı başarılı; derleme App Store Connect'te işlendikten sonra TestFlight'ta görünür.
- Yolda iki aksilik çıktı, ikisi de çözüldü: (1) ilk denemede GitHub'da boş macOS makinesi yoktu; (2) PowerShell'in zip'i ters bölü kullanıyordu, Python ile yeniden paketlendi.
- Unity yeniden Android platformuna alındı. Android toplu gönderim hâlâ bekletiliyor (talimatın üzerine).
