# Sv20: Koridor, "Sulama Kabı"

- **Yer:** Dünya 1 · Bölüm 3 "Misafir Geliyor", 3. seviye (20). **Tür:** Sıralı. **Zorluk:** 4.
- **Fiil:** F12 Yönlendir (çocuğun niyetini doğru hedefe çevir: saksıyı yoluna koy).
- **Kod:** `SahneKurucu.Dunya1_B3.cs` (`Sv20`, `B3SulamaKabiKur`, `B3SuKabiKur`, `B3NoktaKur`, `B3SuSicramasiKur`); bileşen `Kod/Dunya/Seviye/B3_Sulama.cs`. Yeni modeller `Esya/B3_SulamaKabi` (elde), `Esya/B3_SuKabi`, `Mobilya/B3_Nokta`, `Mobilya/B3_SuSicramasi`; yeni simge `sulama`.

## Güdü
Elinde yeşil oyuncak sulama kabı. "Ayakkabılar büyüsün!" diye ayakkabılığa gidiyor.

## Kural
Çocuk bir şeyi sulayacak (vazgeçmez). Yoluna gerçek, susamış bir şey çıkarsa onu sular. Sulanan şey ıslanmaktan zarar görmeyecek bir şey olmalı.

## Doğru çözüm
Raftaki (1,46 m) gerçek çiçekli saksıyı indirip çocuğun yoluna (yere ya da alçak bir yere) koy → plan "Gerçek bir çiçek! Ayakkabıları bırakıp onu sulayacak." → çocuk saksıya gider, sular: **başarı**. Saksı çocuğa da verilebilir (önüne konur, sular).

## Gizli çözüm (yıldız)
Konsolun üstündeki kedinin **boş su kabını** çocuğun yoluna koy (ya da ver): "Kedinin su kabı bomboş!" Koşup doldurur.

## Yanlış hamleler

| Hamle | Sonuç |
|---|---|
| Plastik çiçekli vazoyu yere/alçak yere koymak | bekleyen kaza `vazoSulandi` (geri alınırsa düzelir) |
| Vazoyu çocuğa vermek | kaza, hemen `vazoSulandi` |
| Terliği çocuğa vermek | kaza, hemen `terlikSulandi` |
| Saksıyı geri rafa/yükseğe kaldırmak (çiçek adımında) | plan yine ayakkabılara döner (raf kalıcıdır: saksı bir daha inmez; dikkat) |
| Hiçbir şey | `ayakkabi` |
| Saksı kırılırsa | `kirildi` |

## Kazalar
- `ayakkabi` (Çizim efekti, su sıçraması): "Büyüsünler diye!" Babanın ayakkabıları şimdi iki küçük havuz.
- `vazoSulandi`: Plastik çiçeği suladı, suladı… vazo taştı, kaydı: çat!
- `terlikSulandi` (su sıçraması): Terliği saksı sandı: ağzına kadar doldurdu, sonra giydi. Şıpıdık şıpıdık!
- `kirildi`: Saksı düştü: toprak koridorda, çiçek paspasın üstünde!

## İpucu
`ayakkabi`: "Asıl susayan raftaki çiçek: saksıyı indir, çocuğun yoluna koy." (saksı → yer) · `cicek`: "Saksıyı yerde bırak: çiçek suyunu bekliyor."

## Yerleşim (Koridor)
Çocuk konsolun yanından (-0,5; 0; 1,9) ayakkabılığa (1,0; 0; -1,75) yürür. Yol üstünde: raf sağ duvarda (1,06; 1,4; 0,45), üstünde saksı; portmanto. Konsolda plastik çiçekli vazo ve kedi su kabı. İki terlik yerde. Ayakkabılıkta görünmez hedef `ayakkabilar` ve su sıçraması noktası `suAyakkabi`.

## Yeni modeller
- **B3_SulamaKabi:** 30 cm yeşil boyalı teneke: çanak gövde, koyu bant, üstte kulp, öne uzanan emzik ve süzgeç başı. Elde görsel (`Tutamak` kulpta).
- **B3_SuKabi:** 16 cm emaye kedi su kabı (boş), açık renk kenar.
- **B3_Sulama.cs:** sulama kazasının `nereye`si; çocuk varınca beş dalga mavi damla, ıslak "şıpır" (Sur, tiz) bu noktadan 3B. Kırılma/toz yok (`KazaEfekti.Cizim`).
- **B3_Nokta:** görünmez hedef noktası; kimliği yerleşimde verilir.

## Altı eksen
- **Core Gameplay:** çocuğun güdüsü korunur, hedefi değişir: "ne sulanmalı?" sorusu. Vazo (sahte çiçek) çeldirici.
- **Game Feel:** su sıçraması dalgaları, titreşim; vazo kazası kırılma.
- **Level Design:** saksı yolun üstünde ama yüksekte (çocuk görmez); oyuncu indirip yola koyar.
- **Game UX:** sulama simgesi balonda; plan yazısı yeni hedefi söyler.
- **Audio Design:** su sesi kazanın yerinden 3B, kısa erişim (8 m).
- **Polish:** vazo geri alınınca bekleyen kaza düşer.

## Uyarlama notu
Ayakkabılık prefabında kimlik yok; ortak prefabı değiştirmemek için görünmez `B3_Nokta` ("ayakkabilar") ve su sıçraması noktası eklendi. Saksı olarak Bahçe saksısı (`BahceSaksi1`, kırılgan) kullanıldı.
