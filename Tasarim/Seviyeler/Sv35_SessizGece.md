# Sv35: Salon, "Sessiz Gece"

- **Tür:** Zincirleme, 2 halka. **Zorluk:** Z6. **Fiil:** F18 (sessizlik). **Gece.**
- **Kod:** `SahneKurucu.Dunya1_B5.cs` (`Sv35`).
- **Bileşen:** `Dunya/Seviye/B5_Gicirti.cs`. Prefablar: `Oyuncak/B5_GicirtiliOrdek`, `Oyuncak/B5_LastikTavuk`, `Mobilya/B5_OyuncakSandigi`.

## Güdü
Kedi halıda mışıl mışıl uyuyor (`durum = "uyuyor"`). Çocuk gıcırtılı oyuncaklarla oynayacak: önce kedinin burnunun dibindeki lastik ördek, sonra masadaki lastik tavuk.

## Zincir
1. **Ördek.** Ördeği sürükleyip açık oyuncak sandığına yavaşça koy, kapağa dokunup kapat (`sandikKapali`). Kapaklı dolaba koyup kapatmak da olur (`dolapKapali`). Ardından 2. plan.
2. **Tavuk.** Aynısı tavuk için. Ardından çocuk kanepede esner, kıvrılır: **başarı**.

Öteki oyuncak önceden sessizce kapatılırsa doğru ama erken sayılır; sırası gelince hafızadan geçer.

## Sessizlik kuralı (B5_Gicirti)
Oyuncu oyuncağı bıraktıktan sonraki 3 sn içinde 2,4 m/sn üstü çarpma "VİİİK" öter ve "Dokunuldu → gicirdadi" yayınlar: kedi uyanır (kaza, hemen). Atmak, kısa dokunuşla hoplatmak, yüksekten düşürmek öter. Sürükleyip yavaşça bırakmak ötmez. Çocuğun tekmelediği oyuncak sayılmaz.

## Gizli çözüm
Kanepedeki ayıcığı çocuğa ver: hiç gıcırdamayan oyuncak.

## Yanlış hamleler

| Hamle | Kaza | Metin |
|---|---|---|
| Süre dolar (1) | `ordek` | Ördeği sıktı: VİİİK! Kedi tavana yapıştı. |
| Süre dolar (2) | `tavuk` | Lastik tavuk öttü: VAAAK! Kedi kanepenin arkasına ışınlandı. |
| Oyuncak öttü (atma, hoplatma) | `gicirti` (hemen) | Oyuncak yere çarpıp öttü: VİİİK! Uyuyan kedi füze gibi kalktı. |
| Açık sandıkta / açık dolapta bırakmak | `acikKalmis` | Kapak açık kalmış: oyuncağı kaptı, sıktı, VİİİK! |
| Kanepeye koymak | `kanepe` | Kanepeye zıpladı, altındaki oyuncak bağırdı: VİİİK! |
| Oyuncağı çocuğa vermek | `verdin` (hemen) | Oyuncağı eline verdin: ilk iş sıktı. Kedi tavanda! |

Bütün kazalarda kedi kabarır (`KazaEfekti.KediKabarir`).

## Altı eksen
- **Core Gameplay:** Yer doğru olsa bile hareketin biçimi önemli (sessiz taşı). Açık sandık "neredeyse doğru": kapatmayı unutmak kazadır.
- **Game Feel:** Gıcırtı iki nefesli tiz ses + zerre; kedi kabarır, tüy uçar.
- **Level Design:** Ördek kedinin dibinde (gerilim), tavuk masada, sandık sağ duvarda kapı ile pencere arasında, kapaklı dolap kapının berisinde (ikinci saklama yeri).
- **Game UX:** İpucu: "yavaşça açık sandığa bırak", sonra "kapağa dokun". Simgeler `b5Ordek`, `b5Tavuk`.
- **Audio Design:** Gıcırtı 3B ve gerçekçi erişimli (18 m), sandık kapağı gıcırtısı, kedi tıslaması.
- **Polish:** Sandık duvardan boşluklu (açık kapak duvara değmez). Gıcırtı en çok 0,6 sn'de bir.
