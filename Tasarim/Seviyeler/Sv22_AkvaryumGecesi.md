# Sv22R: Salon (gece), "Akvaryum Gecesi"

- **Yer:** Dünya 1 · Bölüm 3 "Misafir Geliyor", 5. seviye (22, nefes seviyesi). **Tür:** Sıralı. **Zorluk:** 3. `b.gece = true`.
- **Fiil:** F10 Kapat/Söndür (dokunma).
- **Kod:** `SahneKurucu.Dunya1_B3.cs` (`Sv22`). Yeni model yok (Sv8 akvaryumu, TV, kumanda, ayıcık).

## Güdü
Gece yarısı, çocuk uyuyamıyor. Akvaryumun ışığı yanıyor, balıklar dolaşıyor: camı tık tık tıklatmaya gidiyor.

## Kural
Balıklar uyanıksa çocuk da uyanık. Işık sönerse balıklar dibe iner, uyur; çocuk esner.

## Doğru çözüm
Akvaryumun kapağının önündeki ışık düğmesine dokun (`Dokunuldu akvaryumIsigi kapali`) → balıklar uyur → plan "Balıklar uyudu… çocuk esniyor, kanepeye gidiyor." → çocuk ağır ağır kanepeye yürür: **başarı**.

## Gizli çözüm (yıldız)
Kanepedeki **ayıcığı** çocuğa ver: sarılır, uyur (`alir`). Uyku yolunda ayıcık ipucudur, gizli sayılmaz.

## Yanlış hamleler

| Hamle | Durum | Sonuç |
|---|---|---|
| Balık yemini çocuğa vermek | tiktik | kaza, hemen `yem` |
| Kumandaya pili takıp televizyonu açmak (gündüz hilesi) | tiktik, uyku | kaza, hemen `tv` |
| Uykuya giderken akvaryum ışığını yeniden yakmak | uyku | kaza, hemen `uyandi` |
| Hiçbir şey | tiktik | `tiktik` |

## Kazalar
- `tiktik`: Tık tık tık! Balıklar uyandı, çocuk da: gece yarısı balık dansı!
- `yem`: Gece atıştırması: bir kutu yem suya, akvaryum bulanık çorba!
- `tv`: Gece yarısı çizgi film! Uyku kaçtı, çocuk kanepede zıplıyor.
- `uyandi`: Işık yandı: "Günaydın balıklar!" Uyku gözünden uçtu gitti.

## İpucu
`tiktik`: "Akvaryumun ışığını söndür: balıklar uyusun." (ışık düğmesi parlar) · `uyku`: "Işığı kapalı bırak. İstersen ayıcığını da ver."

## Yerleşim (Salon, gece)
Akvaryum sağ duvarda (2,25; 0; 1,6; açı 90), yem kutusu sehpada. Kanepe (ayıcık üstünde), televizyon arka duvarda (0,6; 0; 2,27; pil çekmecede), kumanda masada. Çocuk sol önden (-1,6; 0; 0,4).

## Altı eksen
- **Core Gameplay:** tek dokunuşluk nefes seviyesi; Sv8'in gizli çözümü burada ana çözüm (öğretilen bilgi ödüllendirilir). Gündüzün TV hilesi gece yanlıştır.
- **Game Feel:** ışık sönünce balıkların dibe süzülmesi, çocuğun yavaş, esneyen yürüyüşü (`hizCarpani 0,55`).
- **Level Design:** düğme akvaryumun önünde, çocuğun hedefinde; ayıcık yolun sonundaki kanepede.
- **Game UX:** balık → ay simgesi geçişi; gece karanlığında akvaryum ışığı odak.
- **Audio Design:** düğme tıkı ve balık sesleri akvaryumdan 3B.
- **Polish:** uyku yolunda ışık yeniden yakılırsa hemen kaza (çocuk geri dönmez).
