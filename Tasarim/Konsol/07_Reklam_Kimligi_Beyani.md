# 07 — Google Play: Reklam kimliği (Advertising ID) beyanı

**Yer:** Play Console → **Politika ve programlar → Uygulama içeriği → Reklam kimliği** (*Advertising ID*).
**Durum:** Daha önce yalnız tek satır vardı (Yayin_Listesi: "Play veri güvenliği formunda reklam kimliği beyan edilir"; yayin_uyumluluk.md §6: "kullanılıyor: reklam, analitik"). Bu belge tam cevaptır.

## Cevaplar

| Soru | Cevap | Gerekçe / kanıt |
|---|---|---|
| Uygulamanız reklam kimliği kullanıyor mu? (*Does your app use advertising ID?*) | **Evet** | Manifestte `com.google.android.gms.permission.AD_ID` var (AAB 7 `base/manifest/AndroidManifest.xml`; AdMob `play-services-ads:25.5.0` ve Firebase Analytics ekliyor, `Plugins/Android/mainTemplate.gradle:13, 19`). Android 13+ hedefleyen ve bu izni taşıyan uygulama "Evet" demek zorunda; "Hayır" denirse Play gönderimi reddeder. |
| Reklam kimliğini hangi amaçlarla kullanıyorsunuz? | **Reklam veya pazarlama** (*Advertising or marketing*) · **Analiz** (*Analytics*) · **Sahtekârlığı önleme, güvenlik ve uygunluk** (*Fraud prevention, security, and compliance*) | AdMob: reklam gösterme, ölçme, sahtekârlık önleme (`Cekirdek/ReklamAgi.cs`). Firebase Analytics: 13+ ve izin verilmişse reklam kimliği (`Cekirdek/VeriIzni.cs:68-75`, `Cekirdek/Analiz.cs:60-71`). |
| (Seçeneklerde varsa) Uygulama işlevselliği, Kişiselleştirme, Hesap yönetimi, Geliştirici iletişimleri | **Hayır** | Oyun işlevi reklam kimliğine bağlı değil; hesap yok |

## Tutarlılık
- **02 Veri güvenliği** → "Cihaz veya diğer kimlikler: toplanıyor + paylaşılıyor, amaç reklam/analiz/sahtekârlık" ile aynı.
- **05 Hedef kitle** → 13 altı grup seçildiği için Aileler politikası: *çocuklardan ve yaşı bilinmeyen kullanıcılardan reklam kimliği iletilmemeli.* Koddaki karşılığı:
  - Yaş bilinmeden Firebase hiç başlamaz ve derlemede toplama/izin varsayılanları kapalı: `Cekirdek/Analiz.cs:17-20`, `Editor/DerlemeAraci.cs:133-141`.
  - Yaş bilinmiyorsa bütün izinler kapalı; 13 altında `ad_storage` / `ad_user_data` / `ad_personalization` hep **kapalı** (Firebase reklam kimliği toplamaz): `Cekirdek/VeriIzni.cs:65-76`.
  - AdMob 13 altında: `AgeRestrictedTreatment.Child`, en çok G, yayıncı kişiselleştirmesi kapalı: `Cekirdek/ReklamAgi.cs:49-54`. Reklam SDK'sı yaş kapısından önce başlamaz (`Akis/OyunAkisi.IlkOturum.cs:26-40`).
- İzin manifestten **kaldırılmamalı** (`tools:node="remove"`): 13+ oyuncuda kişiselleştirilmiş reklam geliri buna bağlı (kullanıcı kararı "reklam geliri düşmesin", 2026-12-14).

## Cihazda doğrulanacak (Yayin_Listesi "Cihazda doğrulanacak" maddesiyle aynı; konsoldan önce)
- 13 altı profilde: Firebase DebugView'da `ad_storage = denied`, AdMob isteklerinde reklam kimliği yok (AAID'siz istek).
- İlk açılışta yaş ekranından önce DebugView'da hiç olay yok.
