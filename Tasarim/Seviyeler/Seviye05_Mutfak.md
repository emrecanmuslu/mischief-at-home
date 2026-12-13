# Seviye 5 — Un yağmuru (Mutfak, ilk zamanlı seviye)

**Tür:** Zamanlı (`BolumTuru.Zamanli`, `Durum.sure = 9`) · **Zorluk:** orta · **Kod:** `SahneKurucu.Mutfak.cs → Seviye05()`
**Güdü:** duyusal keyif ("mutfakta kar yağdırmak"). **Öğrettiği:** zamanlı bölüm + "aracı al" kalıbı (Kütüphane 3.8) + çekmece araması.

## Hikâye ve akış
Anne mutfaktan çıkmış. Un paketi 1,55 m'deki açık rafta, altında çocuk kilitli kapaklı dolap (0,95 m). Çocuğun planı: basamak taburesini dolaba dayayıp dolabın üstüne, oradan una çıkmak ve "kar yağdırmak".
1. **Giriş:** çocuk una bakıp kıkırdar (balonda un simgesi), sonra **parmak ucunda** taburesine sokulur. Zamanlı: yürüyüş süresi sabittir (9 sn), oyuncu beklemez.
2. Taburesine 1,3 m kala **20 sn ağır çekim**. Yetişirse kaza `tirmandi`.
3. Çözülünce durum `yetisemedi`: çocuk rafın altına koşar, uzanır, yetişemez → başarı.

| Durum | Hedef | Varınca |
|---|---|---|
| `tabure` | tabure | kaza `tirmandi` (zamanlı 9 sn + 20 sn ağır çekim) |
| `yetisemedi` | un | başarı (uzanır, yetişemez) |
| `masum` | masa | başarı (uslu uslu oturur) |

## Çözümler
- **Doğru:** tabureyi çocuğun alamayacağı yere kaldır: buzdolabının üstü (`buzdolabi1/2`, 1,75 m), açık raf (`rafA1/2`), baharat rafı (`yuksek`), kapaklı dolabın içi + kapağı kapat (`dolapKapali`, çocuk kilitli) → `yetisemedi`.
- **Alternatif doğru (kaynağı kaldır):** unu buzdolabının üstüne ya da kapaklı dolaba koyup kapat → hemen başarı (tabureyle bile ~1,55 m; buzdolabı 1,75 m).
- **Gizli 1 (güdü tatmini):** tezgâhın orta çekmecesindeki **kar küresini** çocuğa ver / önüne koy → çocuk gidip alır, sallar ("kar yağıyor!"). `alir`.
- **Gizli 2 (ters köşe, Brain Test):** tezgâhtaki domates **zamanlayıcıya** dokun → zil çalar; çocuk "kurabiyeler hazır!" sanıp masaya koşar, uslu oturur.
- **Mantıklı ama yanlış (komik kaza):**
  - Tabure tezgâha → "Tabure tezgâhta: çocuk sandalyeden tezgâha, oradan rafa. Pof, kar tatili!"
  - Tabure kapaklı dolabın üstüne (0,95 m) → "Basamak dolabın üstünde hazır bekliyordu: hop hop, un kafasından aşağı!"
  - Tabure masaya/sandalyeye/ocağa (`alcak`, `ocakUstu`) → "Tabure hâlâ boyunda: kaptı, dayadı, tırmandı. Pof!"
  - Tabureyi çocuğa vermek (hemen) → "Taburesini eline verdin: teşekkür edip doğruca una tırmandı!"
  - Unu alçağa indirmek (yer, masa, tezgâh, dolap üstü, ocak; **hemen**: çocuk tabureyi bırakıp una koşar) → "Un tam boyunda: kucakladı, sıktı, pof! Kardan adam oldu!"
  - Unu sert düşürmek (patlar) → `kirildi`.
- Tabureyi yerde başka yere çekmek kaza değildir: çocuk peşinden döner (ağır çekimden önce **zaman kazandırır**, zamanlı bölümün küçük taktiği).

## Eşya × yer tablosu (durum `tabure`)
| Eşya \ Yer | buzdolabı üstü | açık raf | baharat rafı (yuksek) | dolap içi + kapak | dolap üstü | tezgâh | masa/sandalye (alcak) | ocak üstü | yer | çocuğa ver |
|---|---|---|---|---|---|---|---|---|---|---|
| tabure | ✔ yetisemedi | ✔ | ✔ | ✔ | ✘ tabureDolap | ✘ tabureTezgah | ✘ tabureAlcak | ✘ tabureAlcak | çocuk peşinden döner | ✘ hemen |
| un | ✔ başarı | etkisiz (tabureyle yetişir; varışta `tirmandi`) | etkisiz (aynı) | ✔ başarı | ✘ hemen | ✘ hemen | ✘ hemen | ✘ hemen | ✘ hemen | ✘ hemen |
| kar küresi | — | — | — | — | ★ gizli | ★ | ★ | — | ★ | ★ |
| zamanlayıcı (dokun) | ★ gizli → masum |

Kural (tutarlılık): **çocuk tek başına 1,25 m'ye, tabureyle (dolap/tezgâh üstünden) 1,55 m'ye yetişir; buzdolabının üstü ve kilitli dolap her zaman güvenli.**

## Keşif / bulmaca katmanı
- Çekmeceli tezgâh (sağ duvar): üst çekmece **tahta kaşık** (işe yaramaz), orta çekmece **kar küresi**, alt **boş** (boşluk da bilgi). Mantık: kar küresi kıştan kalma süs, "ıvır zıvır" çekmecesinde.
- Kapaklı dolabın kapağı açılır/kapanır (çocuk kilitli; içine eşya konup kapatılabilir — Seviye 1'de öğrenildi).
- Zamanlayıcı: dokunulabilir ve görünür, ama ne işe yaradığını oyuncu kendisi akıl eder.

## Yerleşim (metre; oda 4,5 × 4,5, iç duvarlar ±2,25; kamera (-2,05; 2,5; -2,05), "MUTFAK · KAM 3")
| Nesne | Konum | Açı | Not |
|---|---|---|---|
| Buzdolabı `Mobilya/MtfBuzdolabi` | (-1,85; 0; 1,90) | 0 | arka duvar sol; üstte `buzdolabi1/2` |
| Ocak `Mobilya/MtfOcak` | (-1,10; 0; 1,93) | 0 | üstünde tencere |
| Kapaklı dolap `Mobilya/KapakliDolap` | (-0,10; 0; 2,03) | 0 | üstü `dolap` 0,95 m |
| Duvar rafı `Mobilya/MtfDuvarRafi` | (-0,10; 1,55; 2,125) | 0 | `rafA1` (-0,32), `rafA2` (0,08) |
| Un `Esya/MtfUnPaketi` | (-0,32; 1,55; 2,115) | 0 | rafA1 |
| Tabure `Esya/MtfTabure` | (-0,10; 0; 1,60) | 0 | dolabın önünde |
| Çekmeceli tezgâh `Mobilya/MtfTezgahCekmeceli` | (1,95; 0; 0,75) | 90 | önü -x; çekmeceler z≈1,09 |
| Zamanlayıcı `Esya/MtfZamanlayici` | (1,85; 0,90; 0,42) | 90 | tezgâh üstü |
| Kar küresi `Oyuncak/MtfKarKuresi` | orta çekmece | — | `MtfCekmeceIci(..., 1)` |
| Tahta kaşık `Esya/MtfTahtaKasik` | üst çekmece | 90 | |
| Masa + 2 sandalye | (-0,70; 0; -0,40) / (-0,70; 0; -0,98) / (-1,28; 0; -0,40) | 0 / 0 / 90 | |
| Fizik oyuncakları | tencere (ocak üstü), elma (masa), küp (0,30; 0,09; -0,60) | | çözümü değiştirmez |
| Oda sabitleri | arka lavabolu tezgâh x 0,65..2,25 (`tezgah`), pencere (1,45; 1,62), baharat rafı sağ duvar 1,45 m, saat, kapı sağ duvar önde, oval halı masa altında | | |
| Çocuk | (0,70; 0; -1,40) | 166 | |

## İpucu
1) tabure parlar, 2) buzdolabının üstü (`buzdolabi1`) parlar, 3) tabureden buzdolabına noktalı yol.

## Yeni mekanik
Yeni çalışma-zamanı kodu yok. İlk kez `Durum.sure` (zamanlı yaklaşım) ağır çekimle birlikte kullanılıyor: çocuk parmak ucunda sabit hızla gelir (`hizCarpani 0,6` yavaş adım), son 1,3 m'de 20 sn ağır çekim. Yeni prefablar: mutfak odası, buzdolabı, ocak, duvar rafı, çekmeceli tezgâh, tabure, un, kar küresi, zamanlayıcı, tencere, tahta kaşık, elma.
