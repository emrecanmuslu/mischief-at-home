# 08 — Google Play üretime erişim başvurusu (taslak)

**Durum (2026-12-30):** 14 günlük kapalı test süresi doldu, "Üretime başvur" düğmesi açık. Kapalı testte sürüm 8 (1.0.0) incelemede (ön kontroller geçti). Başvuru, bu sürüm test edenlere açıldıktan sonra yapılacak. **Unutma: başvuru yapılmadı, sürüm 8 onaylanınca yapılacak.**

**Gerçekler (formda tutarlı kalmalı):**
- Kanal: Kapalı test – Alpha. Liste "Korcan Ekip", 19 kişi (aile, arkadaş, iş çevresi karışık).
- Geri bildirim: WhatsApp / mesaj (yazı, sesli not, ekran görüntüsü) ve yüz yüze oynatma.
- Kapalı testte yayımlanan sürümler: 5 (0.1.0, 14 Aralık) → 8 (1.0.0, 30 Aralık).
- Tahmini ilk yıl indirme: 10 bin – 100 bin.
- Hedef kitle: 13 altı dahil (Aileler politikası, `05` belgesi); ücretsiz, reklamlı, isteğe bağlı ipucu satın alımı; bulmacalar internetsiz oynanır (GDD §10).

Cevaplar **Türkçe** yazılır (kullanıcı kararı 2026-12-30). Kutulara olduğu gibi yapıştırılır.

---

## Bölüm 1 — Kapalı testiniz hakkında

### Test kullanıcılarını bulmak ne kadar kolaydı?
**Seçim:** Orta (seçenekli soruysa)

> Küçük bağımsız bir stüdyoyuz; test kullanıcılarını kendi çevremizden tek tek bulduk: aile üyeleri, arkadaşlar ve iş çevremizden kişiler. Aralarında hedef yaş grubumuzda çocuğu olan ebeveynler de var. 12'den fazla kişiye oyunu kurdurmak kolaydı, ancak herkesi 14 gün boyunca aktif tutmak için düzenli hatırlatma yapmamız ve denemeleri için yeni sürümler sunmamız gerekti.

### Test kullanıcılarının uygulamayla etkileşimini açıklayın
> Kapalı teste 19 kişi katıldı. Oyunu kendi telefon ve tabletlerinde, çoğu ana hedef kitlemiz olan çocuklarıyla birlikte oynadı. Onlardan olabildiğince çok bölüm oynamalarını, kafa karıştıran yerleri not etmelerini ve çökme, performans sorunu ya da ekrana sığmayan görünümleri bildirmelerini istedik. Birçok test kullanıcısı her güncellemeden sonra bölümleri yeniden oynayarak düzeltmeleri kontrol etti.

### Test kullanıcılarından aldığınız geri bildirimi ve nasıl topladığınızı özetleyin
> Geri bildirimleri bir WhatsApp grubu ve doğrudan mesajlarla (yazı, sesli not, ekran görüntüsü) ve test kullanıcıları oynarken yanlarında oturup izleyerek topladık. Başlıca geri bildirimler: bazı mekanikler anlaşılmıyordu (bir aletin hangi nesnede kullanıldığı ya da sandık kilidinin nasıl açıldığı), robot süpürge joystick'i bazı telefonlarda çok aşağıda kalıyor ve parmakla ulaşmak zorlaşıyordu, yakındaki büyük nesneler dokunuşu çaldığı için bazı eşyalara dokunmak zordu, bazı modeller gerçek eşyaya benzemiyordu ve birçok bölümde aynı görev fazla tekrar ediyordu.

---

## Bölüm 2 — Uygulamanız hakkında

### Uygulamanızın hedef kitlesi kimdir?
> Mischief at Home; çocuklar, ebeveynler ve kısa, eğlenceli bulmacalardan hoşlanan herkes için hazırlanmış, aile dostu bir bulmaca oyunudur. Telefon ve tablette tek elle dokunarak oynanacak şekilde tasarlandı; temel mekaniği anlamak için okuma gerekmez.

### Uygulamanız kullanıcılara nasıl değer sağlıyor?
> Her bölümde evdeki çocuk bir yaramazlık yapmak üzeredir; oyuncu görünmez bir yardımcı el olarak ev eşyalarına dokunup onları sürükler ve kaza olmadan önce önler. Her yanlış hamle zararsız, komik bir kazaya dönüşür; böylece oyuncu deneyerek öğrenir. Bölümler kısadır (1–3 dakika), elle tasarlanmıştır ve yeni fikirleri adım adım tanıtır. Bu da oyunu sebep-sonuç düşünmeyi ve problem çözmeyi eğlenerek geliştirmenin hafif ve olumlu bir yolu yapar. Oyun ücretsiz oynanır ve bulmacalar internet bağlantısı olmadan da oynanabilir.

### İlk yılda beklediğiniz yükleme sayısı
**Seçim:** 10.000 – 100.000

---

## Bölüm 3 — Üretim hazırlığı

### Kapalı testten öğrendiklerinize göre uygulamanızda ne gibi değişiklikler yaptınız?
> Test kullanıcılarının geri bildirimlerine göre kapalı teste yeni bir sürüm (sürüm 8, 1.0.0) yayımladık. Bu sürümde: aletler artık nesnenin üzerine sürüklenerek kullanılıyor (tornavida ve koli bandı; hedef nesne ve vida vurgulanıyor, böylece oyuncu ne yaptığını görüyor), sandık kilidi mini oyununa daha açık yönlendirmeler eklendi, robot süpürge joystick'i her zaman kolay ulaşılan bir yere taşındı, dokunma seçimi daha güvenilir hale geldi (kapların içindeki gizli eşyalar ve büyük çarpışma alanları artık dokunuşu çalmıyor), ipucu her zaman sıradaki adımı gösteriyor, daha tanınır yeni modeller eklendi (duvar prizi, çoklu priz, zımpara makinesi) ve tekrarı azaltmak için 62–100. bölümlere yeni görev çeşitleri geldi. Ayrıca test kullanıcılarının bildirdiği birçok bölüme özgü hatayı ve animasyon sorununu düzelttik.

### Uygulamanızın üretime hazır olduğuna nasıl karar verdiniz?
> Test kullanıcıları bölümleri bizim yardımımız olmadan bitirebildiğinde, bildirdikleri kafa karıştırıcı noktalar düzeltilip kendi cihazlarında yeniden kontrol edildiğinde ve son sürümde açık bir çökme ya da ilerlemeyi engelleyen bir sorun kalmadığında oyunu hazır kabul ettik. Her bölümü yayından önce gerçek Android ve iOS cihazlarda test ediyor, çökme raporlarını Firebase Crashlytics ile izliyor ve görünümün farklı telefon ve tablet ekranlarına uyduğunu kontrol ediyoruz. Aynı sürüm Apple TestFlight'ta da test edildi.

---

## Gönderim sırası
1. Kapalı testte sürüm 8'in "test kullanıcıları tarafından kullanılabilir" olmasını bekle (Yayın özeti → İncelenmekte olan değişiklikler).
2. Play Console → Kontrol paneli → **Üretime başvur**.
3. Yukarıdaki cevapları ilgili kutulara yapıştır; seçenekli sorularda yukarıdaki seçimi yap.
4. Gönder (kullanıcı kendisi gönderir). İnceleme genelde 7 gün içinde biter; sonuç e-postayla gelir.
5. Onay gelince üretime sürüm: aynı 8 numaralı paket "Sürümü yükselt" ile üretime taşınabilir; aşamalı sunum önerilir.
