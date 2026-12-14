# Mağaza metinleri — Mischief at Home (Mekansuz Games)

App Store ve Google Play sayfa metinleri, 11 dil. Her alan kendi dosyasında kod bloğu içinde; olduğu gibi kopyalanıp yapıştırılır.

## Dosyalar

| Dosya | Dil | App Store / Play Console dil kodu |
|---|---|---|
| `tr.md` | Türkçe | tr |
| `en.md` | İngilizce | en-US (App Store) / en-US (Play); en-GB'ye de kopyalanabilir |
| `de.md` | Almanca | de-DE |
| `fr.md` | Fransızca | fr-FR (fr-CA'ya da kopyalanabilir) |
| `es.md` | İspanyolca | es-ES ve es-MX (Play: es-ES, es-419) — tek metin, iki bölgeye de uyar |
| `pt-BR.md` | Portekizce (Brezilya) | pt-BR |
| `id.md` | Endonezce | id |
| `ru.md` | Rusça | ru |
| `ja.md` | Japonca | ja |
| `ko.md` | Korece | ko |
| `zh-Hans.md` | Basitleştirilmiş Çince | zh-Hans (Play: zh-CN) |
| `ekran_goruntusu_plani.md` | Türkçe | ekran görüntüsü planı, ölçüler, öne çıkan görsel |

Her dosyadaki alanlar: App Store **Name, Subtitle, Promotional Text, Keywords, Description**; Google Play **Title, Short description, Full description**; ilk sürüm için **What's New** (iki mağazada da kullanılır).

App Store ve Play açıklamaları aynıdır; tek fark sıralama satırıdır: App Store'da "Game Center", Play'de "Google Play Games" yazar (mağazada öbür platformun adı geçmesin diye).

## Karakter sayıları (python ile dosyalardan ölçüldü, 2026-12-14)

Sınırın üstünde alan yok.

| Dil | Name (≤30) | Subtitle (≤30) | Promotional Text (≤170) | Keywords (≤100) | Description (≤4000) | Title (≤30) | Short description (≤80) | Full description (≤4000) | What's New (≤170) |
|---|---|---|---|---|---|---|---|---|---|
| tr | 16 | 26 | 141 | 98 | 1451 | 16 | 71 | 1457 | 144 |
| en | 16 | 23 | 139 | 97 | 1493 | 16 | 74 | 1499 | 148 |
| de | 16 | 27 | 160 | 95 | 1626 | 16 | 73 | 1632 | 155 |
| fr | 16 | 25 | 145 | 95 | 1740 | 16 | 75 | 1746 | 151 |
| es | 16 | 29 | 156 | 95 | 1644 | 16 | 76 | 1650 | 159 |
| pt-BR | 16 | 29 | 154 | 93 | 1628 | 16 | 73 | 1634 | 150 |
| id | 16 | 25 | 163 | 97 | 1622 | 16 | 74 | 1628 | 161 |
| ru | 16 | 28 | 153 | 95 | 1513 | 16 | 69 | 1519 | 144 |
| ja | 16 | 13 | 78 | 63 | 734 | 16 | 39 | 740 | 76 |
| ko | 16 | 11 | 84 | 50 | 834 | 16 | 46 | 840 | 82 |
| zh-Hans | 16 | 8 | 54 | 49 | 549 | 16 | 28 | 555 | 52 |

Japonca, Korece ve Çince metinler karakter olarak kısa görünür; bu dillerde bir karakter çok daha fazla anlam taşır, içerik öbür dillerle aynıdır.

## Yazım kuralları (uyulanlar)

- Konumlandırma: 13+ yaş, yetişkinler ve ebeveynler için komik bulmaca. "Çocuklar için" gibi çocuğu hedefleyen ifade yok.
- Rakip adı, "#1", fiyat, emoji ve BÜYÜK HARF yığını yok.
- Keywords: virgülden sonra boşluk yok; adda geçen sözcükler (mischief, home) ve altyazıdaki sözcükler tekrar edilmedi.
- Play kısa açıklamada "ücretsiz", "en iyi" gibi Play'in yasakladığı tanıtım sözleri yok.
- Açıklamaların sonunda reklam ve isteğe bağlı satın alım bilgisi var (reklamları kaldırma, ipucu paketleri).
- "Ters Gün" seviyelerinin adı oyundaki çeviriyle aynı (Opposite Day, Verkehrter Tag, Jour inversé, Día al revés, Dia Invertido, Hari Terbalik, Наоборот-день, 逆さまの日, 거꾸로 하는 날, 反转日).

## Mağazaya girmeden önce kontrol

- App Store'da **Kids kategorisi seçilmez**; yaş derecesi anketinde 13+ çıkacak şekilde doldurulur. Play'de hedef yaş grubu 13+ seçilir (çocuk hedefli değil, Families programına girilmez).
- Bir özelliğin adı oyunda değişirse (ör. "yıldız sandığı", "günlük hediye takvimi") buradaki metinler de güncellenir.
- Ana dili konuşan birine son okuma yaptırmak önerilir (özellikle ja, ko, zh-Hans, id).
