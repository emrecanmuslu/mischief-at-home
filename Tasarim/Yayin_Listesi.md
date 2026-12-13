# Yayın listesi (mağaza incelemesi 2026-12-13)

## Yapıldı
- Paket kimliği `com.mekansuzgames.mischiefathome` (Android, iOS, PC); şirket **Mekansuz Games**; ad **Mischief at Home**.
- Yalnız dikey ekran; Unity açılış ekranı kapalı, yerine MEKANSUZ GAMES logo videosu.
- iOS build numarası 1; Android Minify (Release) açık; Unity Engine Diagnostics kapalı (veri toplanmıyor).
- Ayarlar, Mola, Emeği Geçenler (CC-BY atıfları oyunda), Gizlilik bağlantısı, ilerlemeyi sıfırlama, Android geri tuşu, arka planda mola.
- Hacim profilleri alt varlık olarak kaydediliyor (derlenmiş oyunda ağır çekim ve kamera efekti görünür).
- Hata düzeltmeleri: saydamlaştırıcı yeniden kurulumda bozulmuyor, temizlikte köpük patlamıyor, yol haritası verisi birikmiyor, çift başlatma yok.
- Yıldız kaydı seviye kimliğine bağlı (seviye sırası değişince kaymaz).

- Uygulama ikonu: oyunun çocuğu + vazo balonu, turuncu keçe (`Assets/_Oyun/Arayuz/Ikon/`, üretici `Araclar/Ikon/ikon_yap.py`); Android uyarlanabilir/yuvarlak/eski ve iOS ikonları bağlı.
- Dil: Türkçe + İngilizce tablo (139 metin), cihaz diline göre seçim, Ayarlar'da Dil satırı.

- Oynanış düzeltmeleri: dünya hafızası, erken doğru eşya = şaşkınlık (S4, S6, S7), ipucu adım listesi + kapalı kap parlar (S3, S6, S9, S10), S6'da tabureyi yükseğe kaldırmak çözüm, S9 vana kapalı kalır ve erken hamleler sayılır, dokunma kazaları da bekler. Unity Localization paketi kaldırıldı.

- Performans: renkler paylaşılan malzeme eşleriyle (SRP Batcher uyumlu, MaterialPropertyBlock yok; akan renkler hariç), editör Update'leri oyunda yok, eşyalar dururken ucuz çarpışma kipi (tutulurken/fırlarken sürekli), mobil URP: gölge mesafesi 12 m, HDR kapalı.

- Reklam ve satın alma: AdMob (ödüllü ipucu + seyrek geçiş, Avrupa izin formu), RevenueCat "Reklamları kaldır" + geri yükle (Ayarlar). Şimdilik Google'ın deneme reklam kimlikleri; RevenueCat anahtarları boşken mağaza kapalı.

## Kullanıcıda bekleyen
- **AdMob / RevenueCat kurulumu:** gerçek uygulama ve reklam birimi kimlikleri `Reklam.cs`'e, RevenueCat SDK anahtarları `Magaza.cs`'e; ürün iki mağazada da açılmalı; Play veri güvenliği formunda reklam kimliği beyan edilir.
- **Gizlilik sayfası:** GitHub Pages; metin hazırlanacak, yayına alma onayı kullanıcıda. Oyundaki adres: `Ayarlar.GizlilikAdresi`.
- **Android imza anahtarı (keystore):** kullanıcı oluşturur, parolası depoya girmez; Play App Signing.
- **Play hesabı:** kişisel yeni hesapsa üretimden önce 12 test kullanıcısıyla 14 gün kapalı test.
- **iOS:** Mac + Xcode, Apple Developer üyeliği; şifreleme beyanı `ITSAppUsesNonExemptEncryption=false`.
- **Yaş/hedef kitle:** 13+ (GDD); mağaza metni çocuklara seslenmesin.

## Sırada (Claude)
- Hedef API (Android 35/36) kurulu SDK'ya göre sabitlenmeli.
- Mağaza materyali: ekran görüntüleri, öne çıkan görsel, kısa/uzun açıklama (TR+EN).
- Dünya 1'in 40 seviyesi (`Tasarim/Dunya1_Plani.md`).
