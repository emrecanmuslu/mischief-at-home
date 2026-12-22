# Mağaza — Mischief at Home

Kararlar (2026-12-22, kullanıcı):
- **Ad:** `Mischief at Home: Brain Puzzle` (tr: `Mischief at Home: Zeka Oyunu`); öbür dillerde yerel arama eki. Gerekçe: `Metinler/ad_arastirma.md`.
- **Kategori:** genel, Bulmaca. Karma kitle + yaş ekranı (Kids/çocuk kategorisi değil). ABD ilk sürümde açık.
- **Derecelendirme anketi:** "seyrek ve hafif çizgi şiddet" (dürüst doldurulur).
- **Simge:** oyunun mevcut simgesi (`Assets/_Oyun/Arayuz/Ikon/Ikon_1024.png`).
- **İlk ekran görüntüsü:** yanlış/doğru bölünmüş kare.
- Anahtar sözcüklerde çocuk/bebek/anne/baba sözcükleri yok (çocuk kitlesi riski).

## Metinler (`Metinler/`)
- `appstore_<dil>.md`, `play_<dil>.md` — 11 dil (+ `appstore_en-GB.md`), alanlar kopyala-yapıştır hazır.
- `ozet.md` — karar ve karakter sayısı tablosu; `kontrol_raporu.txt` — son ölçüm.
- `konumlandirma.md`, `ekran_goruntusu_plani.md`, `video_senaryo.md`, `simge_onerileri.md`, `ad_arastirma.md`.
- Metin değişince: `python -I Tasarim/Magaza/Metinler/_arac/uret.py` hepsini yeniden üretir ve sınırları ölçer (kararlar `_arac/veri_karar.py`).

## Görseller
Bu klasördeki PNG'ler (logo, öne çıkan görsel, promo kareleri) 2026-12-17 tarihli; metinlerinde eski bölüm sayısı varsa yeni plana göre yenilenmeli.

## Açık kalanlar
- "3 dünya, 120 seviye, internetsiz, 11 dil" iddiaları yayın sürümüyle doğrulanmalı.
- ja, ko, zh-Hans, id, ru için ana dili konuşan birinin son okuması önerilir.
- Video süresi ve ilk yüklemedeki diller kararı.
