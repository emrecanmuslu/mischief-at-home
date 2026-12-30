# 08 — Google Play üretime erişim başvurusu (taslak)

**Durum (2026-12-30):** 14 günlük kapalı test süresi doldu, "Üretime başvur" düğmesi açık. Kapalı testte sürüm 8 (1.0.0) incelemede. Başvuru, bu sürüm test edenlere açıldıktan sonra yapılacak.

**Gerçekler (formda tutarlı kalmalı):**
- Kanal: Kapalı test – Alpha. Liste "Korcan Ekip", 19 kişi (aile, arkadaş, iş çevresi karışık).
- Geri bildirim: WhatsApp / mesaj (yazı, sesli not, ekran görüntüsü) ve yüz yüze oynatma.
- Kapalı testte yayımlanan sürümler: 5 (0.1.0, 14 Aralık) → 8 (1.0.0, 30 Aralık).
- Tahmini ilk yıl indirme: 10 bin – 100 bin.
- Hedef kitle: 13 altı dahil (Aileler politikası, `05` belgesi); reklamlı, ücretsiz.

Cevaplar İngilizce yazılır (inceleme ekibi için en güvenlisi). Altındaki Türkçe satır yalnız açıklamadır, forma girmez.

---

## Bölüm 1 — Kapalı testiniz hakkında

### Test kullanıcılarını bulmak ne kadar kolaydı?
**Seçim:** Biraz zor / orta (seçenekli soruysa)

> We are a small independent studio, so we recruited testers personally from our own circle: family members, friends and people from our work network, including parents with children in our target age group. Getting 12+ people to install was easy, but keeping everyone engaged for 14 days took regular reminders and new builds to try.

*(Kendi çevremizden: aile, arkadaş, iş çevresi; çocuklu ebeveynler dahil. Kurdurmak kolaydı, 14 gün aktif tutmak hatırlatma ve yeni sürüm gerektirdi.)*

### Test kullanıcılarının uygulamayla etkileşimini açıklayın
> 19 testers joined the closed test. They played the levels on their own phones and tablets, many of them together with their children, which is our main audience. We asked them to play through as many levels as they could, note anything confusing, and report crashes, performance problems and screens that did not fit their device. Several testers replayed levels after each update to check fixes.

*(19 kişi kendi telefon/tabletlerinde, çoğu çocuğuyla oynadı; kafa karıştıran yerleri, çökme, performans, ekrana sığmama durumlarını bildirdiler; güncellemelerden sonra yeniden denediler.)*

### Test kullanıcılarından aldığınız geri bildirimi ve nasıl topladığınızı özetleyin
> We collected feedback through a WhatsApp group and direct messages (text, voice notes and screenshots), and by sitting next to testers while they played. Main feedback: some mechanics were unclear (players did not understand which object a tool was used on, or how to open the chest lock), the robot vacuum joystick was too low on some phones and hard to reach, a few objects were hard to tap because nearby objects caught the touch, some models did not look like the real item, and several levels repeated the same task too often.

*(WhatsApp grubu, mesaj, sesli not, ekran görüntüsü ve yanlarında izleyerek. Ana bulgular: bazı mekanikler anlaşılmadı, süpürge joystick'i bazı telefonlarda çok aşağıdaydı, yakındaki nesne dokunuşu çalıyordu, bazı modeller gerçeğine benzemiyordu, bölümlerde aynı görev çok tekrar ediyordu.)*

---

## Bölüm 2 — Uygulamanız hakkında

### Uygulamanızın hedef kitlesi kimdir?
> Mischief at Home is a casual, family-friendly puzzle game for children and parents, and for anyone who enjoys short, funny puzzles. It is designed for one-handed touch play on phones and tablets, with no reading required to understand the core mechanic.

*(Çocuklar ve ebeveynler, kısa ve komik bulmaca seven herkes; tek elle dokunmatik oynanış.)*

### Uygulamanız kullanıcılara nasıl değer sağlıyor?
> In each level a child is about to cause mischief at home, and the player, as an invisible helping hand, taps and drags household objects to prevent the accident before it happens. Every wrong move turns into a harmless, funny accident, so players learn by experimenting. Levels are short (1–3 minutes), handcrafted, and gradually introduce new ideas, which makes the game a light, positive way to practise cause-and-effect thinking and problem solving. The game is free to play and the puzzles can be played offline.

*(Her bölümde çocuk bir yaramazlığa hazırlanır, oyuncu görünmez el olarak eşyaları dokunup sürükleyerek kazayı önler; yanlış hamle zararsız komik kazaya döner. Kısa, el yapımı bölümler; sebep-sonuç ve problem çözme. Ücretsiz oynanır (isteğe bağlı ipucu satın alımı var), bulmacalar internetsiz oynanır — GDD §10.)*

### İlk yılda beklediğiniz yükleme sayısı
**Seçim:** 10.000 – 100.000

---

## Bölüm 3 — Üretim hazırlığı

### Kapalı testten öğrendiklerinize göre uygulamanızda ne gibi değişiklikler yaptınız?
> Based on tester feedback we published a new closed-test build (version 8, 1.0.0) with: drag-to-use tools (screwdriver and tape are dragged onto the object, and the target and screw are highlighted so players see what they are working on), clearer guidance for the chest-lock mini game, a repositioned robot vacuum joystick that is always easy to reach, more reliable touch selection (hidden items inside containers and large colliders no longer steal taps), hints that always point to the next step, new and more recognisable models (wall socket, power strip, sander), and new task variety in levels 62–100 to reduce repetition. We also fixed many level-specific bugs and animation issues reported by testers.

*(Sürüm 8: aletleri sürükleyerek kullanma ve hedef/vida vurgusu, sandık kilidi yönlendirmesi, ulaşılabilir süpürge joystick'i, güvenilir dokunma seçimi, her zaman sıradaki adımı gösteren ipucu, yeni modeller, 62–100'de tekrarı azaltan yeni görevler, birçok bölüm ve animasyon düzeltmesi.)*

### Uygulamanızın üretime hazır olduğuna nasıl karar verdiniz?
> We considered the game ready when testers could finish the levels without our help, the confusing points they reported were fixed and re-checked on their devices, and we had no open crash or blocking issues on the latest build. We test every level on real Android and iOS devices before release, monitor crash reports through Firebase Crashlytics, and check that the layout fits different phone and tablet screens. The same build has also been tested in Apple TestFlight.

*(Test edenler bölümleri yardımsız bitirebildiğinde, bildirilen sorunlar düzeltilip cihazlarında yeniden denendiğinde ve son sürümde açık çökme/engelleyici sorun kalmadığında. Her bölüm gerçek Android ve iOS cihazlarda denenir, Crashlytics izlenir, farklı ekranlara uyum kontrol edilir; aynı sürüm TestFlight'ta da test edildi.)*

---

## Gönderim sırası
1. Kapalı testte sürüm 8'in "test kullanıcıları tarafından kullanılabilir" olmasını bekle.
2. Play Console → Kontrol paneli → **Üretime başvur**.
3. Yukarıdaki İngilizce cevapları ilgili kutulara yapıştır; seçenekli sorularda yukarıdaki seçimi yap.
4. Gönder (kullanıcı kendisi gönderir). İnceleme genelde 7 gün içinde biter; sonuç e-postayla gelir.
5. Onay gelince üretime sürüm: aynı 8 numaralı paket "Sürümü yükselt" ile üretime taşınabilir; aşamalı sunum önerilir.
