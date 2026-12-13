# Seviye 6 — Banyo: "Babanın tıraş köpüğü"

Kod: `Assets/_Oyun/Kod/Editor/SahneKurucu.Banyo.cs` (`BanyoPrefablari`, `Seviye06`), yeni bileşenler `Dunya/BaloncukSisesi.cs`, `Dunya/KopukPatlamasi.cs`. Simgeler: `Araclar/Arayuz/banyo_simge.py` → `Simgeler/kopuk.png`, `Simgeler/baloncuk.png`.

| | |
|---|---|
| Tür | Zincirleme (2 adım), orta zorluk |
| Güdü | **Taklit** (babası gibi tıraş olmak) + **duyusal keyif** (köpük sıkmak) |
| Öğrettiği | **Birleştir** (şişe + çubuk) ve **değiştir/takas** ("yerine" güvenli eşya) |
| Görev panosu | "Babanın tıraş köpüğü çocuğa göz kırpıyor!" (çözümü söylemez) |
| Bitiş | "Ayna tertemiz kaldı!" |
| Kamera | (-1,3; 2,4; -1,3), "BANYO · KAM 3" |

## Akış

1. **Giriş:** çocuk kapıdan girmiş (0,9; 0; -0,7), lavabodaki köpüğe bakıp kıkırdar (balon: köpük simgesi + "!"), sinsi sinsi (hız 0,7) tezgâha yürür. Köpüğe 2 m kala **20 sn ağır çekim**. Yetişirse kaza `aynaKopuk`.
2. **Adım 1 — kaldır:** köpüğü çocuğun yetişemeyeceği yere koy: **aynalı dolabın içi** (1,31 m; açık ya da kapalı), **küvet üstü raf** (1,55 m) ya da 1,2 m üstü herhangi bir yer. Çocuk "?" der, mızmızlanır ve **tabureye** yönelir (tırmanıp dolaba uzanacak). Tabureye 1,2 m kala yeni 20 sn ağır çekim; yetişirse kaza `tirmandi`.
3. **Adım 2 — yerine ver:** dolaptaki **baloncuk şişesine** paspasın altındaki **üfleme çubuğunu** tak (birleştir), hazır şişeyi **çocuğa ver ya da köpüğün yerine (tezgâhtaki yuva) koy** ya da çocuğun yetiştiği herhangi bir yere bırak → çocuk koşar, şişeyi alır, kameraya dönüp kıkırdar: **başarı**.
   - Hazır şişeye **dokunmak** baloncuk üfler → çocuk baloncukların peşine koşar: başarı.

Kural (tutarlılık): *köpük gözünün önündeyken çocuk ona kilitlidir; köpük ortadan kalkınca güdüsünü tatmin edecek bir şey ister. Baloncuk uçuşmaya başlarsa (gösteri) her şeyi unutur.*

## Çözümler

| Sonuç | Hamle |
|---|---|
| **Doğru** | Köpük → aynalı dolap / raf / yüksek; sonra hazır şişe → çocuk / köpüğün yeri / yer / alçak / küvet / klozet / sepet / lavabo dolabı içi (çocuk gidip alır) ya da üfle |
| **Gizli (+1 yıldız)** | Köpük daha tezgâhtayken şişeyi hazırla ve **dokunup üfle** → çocuk köpüğü unutur, baloncukları kovalar (Brain Test: "saklama, dikkatini çek") |
| **Ters köşe (yarı doğru)** | Kapı yanındaki **ışık düğmesi**: ışığı söndür → çocuk karanlıktan korkup annesine kaçar; ama ev kararır, Temiz ev yıldızı gider ("Ev karanlıkta kaldı!") |
| **Mantıklı ama yanlış** | Çamaşır sepetine saklamak · küvete atmak · klozetin kapağına koymak · **lavabo dolabına** koymak (kapağı kapatsan da: çocuk kilidi yok) · yere / alçak bir yere koymak · köpük dururken şişeyi vermek (yanlış sıra) · **çubuksuz** şişeyi vermek |

## Keşif ve bulmaca katmanı (mantık çerçevesi)

- **Aynalı dolap (aç, dokun):** babanın dolabı. Baloncuk şişesi burada çünkü çocuk onu döküyor, anne-baba yukarı kaldırmış. Köpüğün de doğru yeri burası (gerçek ebeveyn de böyle yapar). Açılınca kamera 1,6x yaklaşır (Yakindan). Üst rafta babanın krem kavanozu, tıraş fırçası, diş fırçası bardağı (süs).
- **Paspas (kaldır, sürükle):** üfleme çubuğu son banyoda paspasın altına kaymış; sapının ucu paspasın kameraya bakan kenarından 3–4 cm görünür (görünür ipucu).
- **Birleştir:** çubuk şişenin ağzına bırakılınca kayıp yerine oturur, şişede çubuk belirir, birkaç minik baloncuk çıkar; şişenin kimliği `sise` → `baloncuk`. Çubuksuz şişeye dokununca boş sallanır.
- **Lavabo dolabı (aç):** içinde iki tuvalet kâğıdı rulosu — aranan her yerde işe yarar şey çıkmaz; aynı zamanda "kilitsiz dolap" yanlışını öğretir (Bölüm 1'deki çocuk kilitli dolabın tersi).

## Ağır çekim ve son an

| Durum | Hedef | Ağır çekim | Yetişirse |
|---|---|---|---|
| `kopuk` | köpük kutusu | 2,0 m kala, 20 sn | `aynaKopuk` |
| `tabure` | basamak taburesi | 1,2 m kala, 20 sn | `tirmandi` |
| `kovala` | baloncuk şişesi (koşar) | yok | başarı |

## Kazalar (kısa, komik, kimse incinmez)

Köpük kutusu (ya da şişe) fırlar, patlar, köpük topakları saçılıp yere süzülür (`KopukPatlamasi`).

| Kimlik | Metin |
|---|---|
| aynaKopuk | Fışşş! Babası gibi tıraş oldu: ayna, lavabo, kendisi... hepsi köpük! |
| tirmandi | Tabureye çıktı, köpüğü yine buldu: fışşş! Ayna köpük dağı oldu! |
| sepet | Köpük sepetten çıktı: çoraplar köpükten kardan adam oldu! |
| kuvet | Küvetteki köpüğü kaptı: banyo köpük denizine döndü! |
| klozet | Klozet kapağı berber koltuğu oldu: köpükten sakal bıraktı! |
| lavabo | Lavabo dolabında çocuk kilidi yoktu: kapak açıldı, köpük fışkırdı! |
| yer | Yerdeki kutuya bastı: fışşş! Banyo kaydırak oldu! |
| alcak | Uzandı, köpüğü kaptı: fışşş! Ayna bembeyaz! |
| ikiKopuk | Bir elinde baloncuk, bir elinde köpük: banyo köpük şenliğine döndü! |
| sise | Çubuksuz şişeyi başına dikti: baloncuk suyu tepeden aktı, saçlar köpük! |

Yanlış yer kazaları anında değildir (çocuk yürürken düzeltilebilir); ağır çekimde ve "çocuğa ver" hamlelerinde hemen oynar.

## Eşya × yer tablosu (kütüphane dersi)

| Eşya \ Yer | aynaIci / aynaKapali | banyoRafi / yuksek | kopukYeri | cocuk | yer / alcak | kuvet / klozet / sepet | lavaboIci / Kapali |
|---|---|---|---|---|---|---|---|
| kopuk (durum 1) | → durum 2 | → durum 2 | (yerinde: hamle değil) | kaza alcak (hemen) | kaza yer / alcak | kaza kuvet / klozet / sepet | kaza lavabo |
| kopuk (durum 2) | — | — | kaza alcak | kaza alcak (hemen) | kaza | kaza | kaza lavabo |
| sise (çubuksuz) | — | — | d2: kaza sise | kaza sise (hemen) | d2: kaza sise | — | — |
| baloncuk (hazır) d1 | — | — | kaza ikiKopuk | kaza ikiKopuk (hemen) | — (ilgilenmez) | — | — |
| baloncuk (hazır) d2 | — (yetişemez) | — | **başarı (alır)** | **başarı** | **başarı** | **başarı** | lavaboIci: başarı |
| baloncuk dokun (üfle) | d1: **gizli** → kovala · d2: kovala | | | | | | |
| ışık düğmesi | her durumda: yarı doğru başarı (ev kararır) | | | | | | |

Durum 2 başında hazır şişe zaten köpüğün yerindeyse (nokta yuva dolu) sonuç kısa bir duraksamayla hemen gelir (`HazirGecis`).

## İpucu

- Durum `kopuk`: 1) köpük parlar, 2) aynalı dolap kapağı parlar, 3) köpükten dolaba noktalı yol.
- Durum `tabure`: 1) üfleme çubuğu parlar (paspasın altında), 2) şişenin ağzındaki halka parlar, 3) çubuktan şişeye noktalı yol (en zor adım birleştirme olduğu için ipucu onu gösterir).

## Yerleşim planı (metre; x sağ, z arka; kamera sol ön köşede)

Oda 3 × 3 m (iç duvarlar x ±1,5, z ±1,5), tavan 2,6 m. Zemin 50 cm karo; sağ ve arka duvarın alt 1,2 m'si fayans + çamgöbeği bordür.

| Nesne | Prefab | Konum | Not |
|---|---|---|---|
| Oda | Oda/Banyo | 0,0,0 | kapı sağ duvar z -0,85; buzlu pencere arka duvar (1,05; 1,85) |
| Lavabo dolabı | Mobilya/Lavabo | (-0,35; 0; 1,24) | 70×82×46 cm, çanak lavabo + musluk, kapak (kilitsiz), `kopukYeri` tezgâhın sağ önü |
| Aynalı dolap | Mobilya/AynaDolabi | (-0,35; 1,25; 1,39) | 56×60×16 cm, iç taban 1,31 m |
| Klozet | Mobilya/Klozet | (-1,12; 0; 1,47) | kapak üstü 0,4 m (`klozet`) |
| Havlu askısı | Mobilya/HavluAskisi | (0,36; 1,05; 1,47) | süs |
| Küvet | Mobilya/Kuvet | (1,095; 0; 0,67) | 75×160 cm, kenar 0,55 m (`kuvet`) |
| Banyo rafı | Mobilya/BanyoRafi | (1,37; 1,55; 0,95) | küvet üstü, şampuanlar (`banyoRafi`, güvenli) |
| Çamaşır sepeti | Mobilya/CamasirSepeti | (-1,15; 0; 0,5) | 42×50×34 cm (`sepet`) |
| Işık düğmesi | Esya/IsikDugmesi | (1,473; 1,1; -0,3), 90° | kapının yanında |
| Tıraş köpüğü | Esya/TirasKopugu | (-0,14; 0,822; 1,16) | `kopuk`, 24 cm |
| Sabun | Esya/Sabun | (-0,13; 0,822; 1,36) | kaygan fizik oyuncağı |
| Baloncuk şişesi | Oyuncak/BaloncukSisesi | (-0,45; 1,312; 1,38) | aynalı dolabın içinde, `sise` |
| Üfleme çubuğu | Oyuncak/BaloncukCubugu | (0,5; 0,001; 0,25) | paspasın altında, ucu görünür |
| Paspas | Esya/BanyoPaspasi | (0,45; 0,012; 0,55) | 50×75 cm, başta sabit |
| Tuvalet kâğıdı ×3 | Esya/TuvaletKagidi | lavabo dolabında ×2 (`rulo2`, `rulo3`), rezervuar üstünde ×1 | |
| Lastik ördek | Oyuncak/LastikOrdek | (1,1; 0,105; 0,05) | küvetin içinde |
| Basamak taburesi | Esya/Tabure | (0,35; 0; -1,15) | çocuğun 2. adımdaki hedefi |
| Çocuk | — | (0,9; 0; -0,7), 331° | |

Duvar öğeleri (aynalı dolap, havlu, raf, ışık düğmesi, pencere, kapı) yalnız görünen sağ ve arka duvarda. Çözüm eşyaları açılışta ya da tek çevirişle görünür; sepet ve tabure kameranın dik altında kalmasın diye ≥1,7 m uzakta.

## Fizik oyuncakları (çözümü değiştirmez)

Lastik ördek (zıplar), sabun (çok kaygan), tuvalet kâğıdı ruloları, paspas, tabure.

## Yeni mekanik

- **Şişe + çubuk birleştirme** (`BaloncukSisesi`): pil + kumanda kalıbının akrabası, ama sonuç eşyanın **kimliğini değiştirir** (`sise` → `baloncuk`): bölüm verisi "çubuksuz" ve "hazır" şişeyi ayrı tanır, ek motor kodu gerekmez. Hazırken dokunmak baloncuk üfler (`Dokunuldu baloncuk → ufuruldu`).
- **Köpük patlaması** (`KopukPatlamasi` + `KopukEfekti`): kazada fırlayan kutu kırılınca (Kir → pasif) havuzlu keçe köpük topakları savrulur, yere süzülür, 2 sn kalır, söner; baloncuklar salınarak yükselip "pıt" diye söner. Update yok.

## Test edilecekler

- 20 sn içinde adım 2 (dolabı aç, şişeyi al, paspası kaldır, çubuğu tak, şişeyi ver) sığıyor mu? Oyuncu adım 1 sırasında keşfi önceden yapabilir; sığmazsa tabure mesafesi büyütülür.
- Çubuğun ucu paspasın kenarından yeterince görünüyor mu?
- Ayna dolabının kapağı kameradan uzağa açılıyor mu (MenteseSec), içindeki şişe ekranda rahat tutuluyor mu?
- Ağır çekimde tabure sürüklenirse çocuk eski yere varıp yine `tirmandi` kazası verir (kural gereği; metin tabureyi anar).
