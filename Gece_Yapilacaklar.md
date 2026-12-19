# Gece Yapılacaklar

> Kullanıcı bilgisayar başında değilken ("gece işlerini yap" dediğinde) toplu yapılacak işler. Burada yalnız **Türkçe** yazılır.
> Yeni bir iş eklenince en alta madde olarak yazılır; yapılınca ✅ konur ve tarihi eklenir.

## Nasıl yapılır (çeviri)
1. `python -I Araclar/Dil/dil_cikar.py` ile CSV'ye düşen yeni anahtarlar kontrol edilir; Türkçe ve İngilizce hazır olmalı.
2. Öbür 9 dil (de, fr, es, pt-BR, id, ru, ja, ko, zh-Hans): `python -I Araclar/Dil/dil_google.py hepsi <geçici klasör>`, sonra her dil için `python -I Araclar/Dil/dil_cikar.py --aktar <dil> <klasör>/<dil>.json`.
3. CSV her zaman `utf-8-sig`, `lineterminator='\n'` ile yazılır. Konsola Türkçe/Unicode yazdırılmaz.
4. Oyun adı çevrilmez (`{1}` yer tutucusu); çeviriler kısa ve ekrana sığar.
5. Bitince tek commit: "Çeviri: <anahtar grubu> 9 dil".

## Bekleyen çeviriler (yalnız Türkçe/İngilizce hazır; 9 dil eksik)
- `ayarlar.testSifirla`: "Test: her şeyi sıfırla" (geçici özellik; mağazadan önce kaldırılacağı için düşük öncelik)
- `ayarlar.testSifirlaOnay`: "Emin misin? Tekrar dokun" (geçici)
- `ayarlar.testSifirlandi`: "Sıfırlandı. Uygulama kapanıyor..." (geçici)
- `paylas.abajur`: "Yeni şapkam nasıl olmuş?" (kaza paylaşım başlığı)
- `paylas.rulo`: "Tuvalet kâğıdı mumyası iş başında!"
- `paylas.yem`: "Yem kutusu başıma devrildi!"
- `paylas.krema`: "Krema yüzüme çok yakıştı!"
- `paylas.hediye`: "Hediyeyi ben açtım, fiyonk da benim!"
- `paylas.kitap`: "Kitap yağmurunda yıldızları saydım"
- `paylas.corap`: "Kayıp çorabı buldum: başımda!"
- `paylas.ter`: "Az kalsın paçayı kurtarıyordum!"
- **Meta Ev (Entegrasyon Aşama 5, 2026-12-19) — 9 dil çevirisi bekliyor** (tr+en hazır): 132 anahtar.
  - Arayüz: `ev.*` (Evim kartı, panorama, Düzenle çekmecesi/sekmeler/hap, şekil, kartpostal; ör. `ev.baslik`, `ev.sekme*`, `ev.alFiyat`, `ev.sekilSigmaz`, `ev.kartpostalBaslik`, `ev.yeniOdaBildirim`), `bildirim.evOda1/2/Baslik`, `paylas.oda`, `paylas.odaMuhur`.
  - Oda/şekil/eşya adları: `ev.oda.*` (6), `ev.sekil.*` (14), `ev.esya.<oda>.<esya>` (76) — kaynak `Assets/_Oyun/Kod/Veri/EvMetinleri.cs` (otomatik üretilir).
  - Kaldırılan eski anahtarlar (artık kullanılmıyor): `ev.dondur, ev.fiyat, ev.geri, ev.kaldir, ev.kaydir, ev.kilitli, ev.kilitliNot, ev.oncecapa, ev.oncecapaUyari, ev.reklamYildiz, ev.yildiz`.

## Bekleyen diğer gece işleri
- (şimdilik yok)
