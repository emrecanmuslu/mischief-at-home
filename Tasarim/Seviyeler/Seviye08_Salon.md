# Seviye 8: Salon, "Balıklar acıktı mı?"

- **Tür:** Zincirleme. **Zorluk:** orta-zor.
- **Kod:** `Assets/_Oyun/Kod/Editor/SahneKurucu.Seviye08_10.cs` (`Seviye08`).
- **Bileşen:** `Dunya/Akvaryum.cs`.

## Güdü
Çocuk yardım etmek ister: balıkları kendisi besleyecek. Akvaryum sehpasındaki koca yem kutusunu (0,71 m, eli yetişir) bütünüyle suya boşaltmaya gider.

## Kural
Çocuk eli yeten "yemi" akvaryuma döker. Yem kutusu ortadan kalkarsa başka yem arar: saksıdan balıklara "solucan" çıkarır. Onu tek bir şey kalıcı olarak durdurur: balıkların bugünkü öğünü gerçekten verilmeli.

## Doğru çözüm (keşif ve bulmaca)
1. Sağ duvardaki kapaklı dolabı aç. İçinde haftalık (tatil) yemliği vardır: beş renkli bölmesi olan bir tepsi.
2. Yemliği akvaryumun ışıklı kapağına koy. Burası 1,25 m yükseklikte, kalıcı bir yuvadır; yemlik buraya oturduktan sonra bölmeleri dokunulabilir olur.
3. Akvaryumun üstündeki **yem çizelgesine** bak. Kırmızı ve sarı tiklidir; tiksiz ilk kare **yeşil**dir, yani bugün yeşil.
   Yemlikte de kırmızı ve sarı bölmeler açık ve boştur, bu da aynı ipucunu verir.
4. Yeşil bölmeyi aç. Bir tutam yem suya düşer, balıklar yukarı çıkıp yer (`Dokunuldu akvaryum → doydu`).
   Çocuk akvaryuma koşar ve izler: **başarı**.

## Mantıklı ama eksik (zincir)
- Yem kutusunu rafa, yükseğe ya da kapalı dolaba kaldırmak çocuğu durdurmaz. Çocuk bu kez **saksıya** yönelir ve 20 saniyelik yeni bir ağır çekim başlar.
- Saksıda da doğru çözüm aynıdır.

## Yanlış hamleler (kaza)

| Hamle | Kaza | Metin |
|---|---|---|
| Yem kutusunu yere, halıya, kanepeye ya da açık dolaba koymak | `yemAlcak` (ertelenir) | Kutuyu buldu, kapak fırladı: halıya yem yağdı! |
| Yem kutusunu çocuğa vermek | `yemAlcak` (hemen) | (aynı) |
| Yanlış bölmeyi açmak (mavi ya da mor) | `fazlaYem` (hemen) | Yanlış gün! İki öğün birden: akvaryum çorbaya döndü. |
| Yemliği çocuğa vermek | `yemlikVer` (hemen) | Haftalık yemlik çocuğun elinde: bir haftanın yemi bir dakikada suda! |
| Hiçbir şey yapmamak (kutu) | `yemDoldu` | Bütün kutuyu akvaryuma boşalttı: balıklar yem bulutunda kayboldu! |
| Hiçbir şey yapmamak (saksı) | `toprak` | Balıklara solucan aradı: saksının toprağı salona yayıldı! |

## Gizli çözüm (yıldız)
Akvaryumun ışık düğmesine bas. Işık söner, su kararır ve balıklar dibe inip uyur. Çocuk parmak ucunda yaklaşır ("şşş"): **başarı**, gizli yıldız.
Ters köşe mantığı şu: uyuyan balık acıkmaz.

## Ağır çekim
Her iki planda da `agirCekim = 20`, `agirCekimMesafe = 2,5`.

## Eşya × yer tablosu (durum "yem")

| Eşya \ Yer | raf / yuksek / dolapKapali | yer / alcak / kanepe / dolap / dolapIci | cocuk | yemlikYeri |
|---|---|---|---|---|
| yem | → saksi | kaza yemAlcak | kaza (hemen) | (kabul etmez) |
| yemlik | serbest | serbest | kaza yemlikVer | bölmeler açılır |

## Altı eksen
- **Core Gameplay:** Bir keşif adımı var (dolap), ardından bir bulmaca (renk günü). Risk-ödül: yanlış bölme anında kazadır, ışık ise gizli bir kestirmedir.
- **Game Feel:** Bölme kapağı açılır, yem taneleri batar, balıklar yükselip zıplar. Yanlış bölmede su bulanır, ışık kapanınca su kararır.
- **Level Design:** Sağ duvar şöyle bir hikâye anlatır: dolap (araç) → akvaryum (hedef) → çizelge (ipucu). Saksı ise arka duvarda ikinci hedeftir.
- **Game UX:** İpucu yemliği ve yemlik yerini parlatır. Çizelge dil bağımsızdır.
  Bölmeler küçüktür (~9 cm); yakınlaştırma yardımcı olur.
- **Audio Design:** Kapak sesi, yemin suya düşme sesi ve akvaryum ışığının tık sesi. Hepsi 3B'dir ve Akvaryum ile DokunEsya üstünden çalar.
- **Polish:** Bölmeler tek kullanımlıktır (`tekSefer`). Yemlik akvaryuma konmadan bölmelerden yem dökülmez.
