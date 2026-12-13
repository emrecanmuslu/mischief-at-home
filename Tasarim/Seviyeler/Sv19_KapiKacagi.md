# Sv19: Koridor, "Kapı Kaçağı"

- **Yer:** Dünya 1 · Bölüm 3 "Misafir Geliyor", 2. seviye (19). **Tür:** Zincirleme. **Zorluk:** 5.
- **Fiil:** Kilit + sıra (kilitle, sonra anahtarı yükseğe as; ters sıra kaza).
- **Kod:** `SahneKurucu.Dunya1_B3.cs` (`Sv19`, `B3KapiKilidiKur`, `B3AnahtarAskisiKur`, ortak `B3AnahtarDurumu`/`B3AnahtarKazalari`); bileşen `Kod/Dunya/Seviye/B3_KapiKilidi.cs`. Yeni modeller `Mobilya/B3_KapiKilidi`, `Mobilya/B3_AnahtarAskisi`; yeni simge `kapi`.

## Güdü
Pijamalı çocuk dış kapıdan sıvışıp merdivenlere çıkacak ("misafir gelmeden ben karşılarım!").

## Kural
Kapı açıksa çıkar. Kilitliyse ama anahtar kilitteyse anahtarı çevirip açar. Anahtar yetişebileceği yerdeyse (1,2 m altı) alır ve açar.

## Doğru çözüm (sıra önemli)
1. Konsolun tepsisindeki anahtarı kapının kilidine tak → anahtar içeri girer, çeyrek tur döner, dil karşılığa kayar ("çat-çut"): `Dokunuldu kapiKilidi kapali`. Plan: "Kapı kilitli! Ama anahtar kilitte: çevirmeye gidiyor." (yeni 20 sn)
2. Anahtarı kilitten al (kapı kilitli kalır), sağ duvardaki yüksek anahtar askısına as (ya da yüksek bir yere koy): **başarı**.

## Gizli çözüm (yıldız)
Ayakkabılığın üstündeki **yumağı** herhangi bir yere at: kapının dibinde uyuyan kedi uyanıp yumağın peşine düşer, çocuk da kapıyı unutup kediyi kovalar.

## Ters sıra (kaza)
Anahtarı önce askıya asmak: kapı hâlâ açıktır → **kaza, hemen** `acikKapi` (askı kalıcıdır, geri alınamaz).

## Yanlış hamleler

| Hamle | Durum | Sonuç |
|---|---|---|
| Anahtarı askıya/yükseğe kilitlemeden asmak | kapi | kaza, hemen `acikKapi` |
| Anahtarı çocuğa vermek | kapi, anahtar | kaza, hemen `anahtarVer` |
| Anahtarı kilitten alıp yere/alçağa koymak | anahtar | bekleyen kaza `anahtarYerde` |
| Hiçbir şey | kapi / anahtar | `kacti` / `kilitActi` |

## Kazalar (hepsi dış kapıda)
- `kacti`: Kapı açıktı: pijamalı kaçak merdivende, terlikler koridorda kaldı!
- `acikKapi`: Anahtar askıda, kapı ardına kadar açık: kaçak çoktan bahçede!
- `kilitActi`: Anahtar kilitteydi: çocuk çevirdi, kapı açıldı, pijamalı kaçak merdivende!
- `anahtarYerde`: Anahtarı yerde buldu: "Ben açarım!" Kilit çat, kapı ardına kadar açık.
- `anahtarVer`: Anahtarı eline verdin: doğru kapıya, kilidi açıp merdivenlere koştu!

## İpucu
`kapi`: "Konsoldaki anahtarı kapının kilidine tak." · `anahtar`: "Anahtarı kilitten çıkar, sağ duvardaki askıya as."

## Yerleşim (Koridor)
Konsol (0,94; 0; 1,75), anahtar tepside (0,94; 0,818; 1,94). Kilit kapının önünde, kolun altında (0,47; 0,86; 2,735). Anahtar askısı sağ duvarda (1,2; 1,62; 0,2), boş kanca 1,5 m. Portmanto, ayakkabılık (üstünde yumak). Arka duvarda çocuğun kedi resmi, altında uyuyan kedi (-0,8; 0; 1,95). Çocuk koridorun başından (-0,35; 0; -1,6) yürür.

## Yeni modeller
- **B3_KapiKilidi:** 11 x 8,5 cm demir gömme kilit kasası, pirinç anahtar aynası, sürgü dili, kasada karşılık. Duvar yuvası `kapiKilidi` (yalnız anahtar).
- **B3_KapiKilidi.cs:** anahtar oturunca (0,62 sn) deliğe itilir, çeyrek tur döner, dil kayar; Kapak + Tik sesleri kilitten 3B, pirinç kıvılcım, titreşim. Sonra yuvanın kalıcılığı kalkar: anahtar kilitte durur ama alınabilir. Alınınca kalıcılık geri gelir (yeniden takılırsa yine tutar ve yine alınabilir olur).
- **B3_AnahtarAskisi:** ev biçimli tahta askı (çatı, pencere), üç pirinç kanca; iki yanda süs anahtarlar, ortadaki boş kanca duvar yuvası `anahtarAskisi` (kalıcı, anahtar dişleri aşağı sarkar).

## Altı eksen
- **Core Gameplay:** iki adımlı sıra: "kilitle" doğal ilk düşünce ama yetmez; anahtar kilitte kalınca yeni tehlike doğar.
- **Game Feel:** anahtar dönüşü, dil kayması, "çat-çut", titreşim.
- **Level Design:** anahtar kapıya yakın (konsol), askı uzakta sağ duvarda: oyuncu koridoru kullanır.
- **Game UX:** kapı simgesi balonda; kilitte ve askıda sarı halka ipucu.
- **Audio Design:** kilit sesleri kilitten 3B; kaçış kazasında dış kapı.
- **Polish:** anahtar yeniden takılabilir; kapı kilitli kalır; yumak ile kedi gizli yolu her iki durumda geçerli.
