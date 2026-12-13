# Sv04: Çocuk odası, "Uykucu Kedi"

- **Yer:** Dünya 1 · Bölüm 1 "Günaydın", 4. seviye. **Tür:** Sıralı. **Zorluk:** 3.
- **Fiil:** F5 Zararsız kıl (sesi boğ). İlk kez öğretilir.
- **Kod:** `SahneKurucu.Dunya1_B1.cs` (`Sv04`, `B1DavulKur`), bileşen `Assets/_Oyun/Kod/Dunya/Seviye/B1_Davul.cs`. Yeni model `Mobilya/B1_Davul`, yeni simge `davul`.

## Güdü
Kedi halıda kıvrılmış uyuyor (`Yerlesim.durum = "uyuyor"`). Burnunun dibinde oyuncak davul var; çocuk "GÜM GÜM" çalmaya gidiyor.

## Kural
Davul ağır, yerinde durur (taşınmaz). Çalınacak; mesele **sesi**. Kedi uyanırsa (ses, oyuncak) kaza.

## Doğru çözüm
1. Yatağın yastığını al.
2. Davulun üstüne koy (`Konuldu yatakYastigi → davulUstu`). Plan: "Davulda yastık var: pof pof konseri!"
3. Çocuk davula varır, çalar: yastık her vuruşta basılıp kabarır, bir iki tüy uçar, ses boğuk ve kısık. Kedi uyumaya devam eder: **başarı**.

Yastık geri alınırsa (`Alindi yatakYastigi davulUstu`) plan yine "davul" olur.

## Gizli çözüm (yıldız)
Yatağın üstünde oturan **ayıcığı** çocuğa ver: davulu unutur, ayıcığa ninni söyler (`alir`).

## Ters köşe tuzak
Sv03'te yumak çözümdü; burada **yanlıştır**: yumak nereye konursa konsun (kule tepesi dahil) kedi uyanır ve peşine düşer. Oyuncuya "her kedi sorunu yumakla çözülmez" dersi.

## Yanlış hamleler

| Hamle | Kaza | Not |
|---|---|---|
| Küpü davulun üstüne koymak | `kup` | ertelenir; küp geri alınırsa düzelir |
| Yastığı çocuğa vermek | `yastikVer` | hemen |
| Yumağı herhangi bir yere koymak ya da çocuğa vermek | `yumak` | hemen (kedi zaten uyanır) |
| Hiçbir şey yapmamak | `gum` | ağır çekim biter |

## Kazalar (hepsi `KediKabarir`: kedi tıslar, kabarır)
- `gum`: GÜM GÜM! Kedi tavana fırladı, çocuk kendi davulundan korktu!
- `kup`: Küp davulda tak tak zıpladı: kedinin tüyleri diken diken!
- `yumak`: Yumağı gören kedi uyandı: kovalamaca başladı, uyku bitti!
- `yastikVer`: Yastığı kaptı: "Yastık savaşı!" Kedi tek gözünü açtı, kaçtı!

## İpucu
`yatakYastigi → davulUstu`: "Yatağın yastığını davulun üstüne koy: ses boğulsun." (davulun üstünde sarı işaret parlar)

## Ağır çekim
"davul" planında `agirCekim = 20`, `agirCekimMesafe = 2,5`; çocuk parmak ucunda (`hizCarpani 0,85`). "pofpof" planında ağır çekim yok: ödül anı hızlı gelsin.

## Yeni model: B1_Davul
Çap 37 cm, boy 30 cm. Kiremit gövde (Canak3B profil), hafif kubbeli krem deri, pirinç renkli iki çember, gövdede zikzak gergi ipi ve düğümler, yanda yerde iki tahta baget (süs). Kutu çarpıştırıcı (yol haritasında engel), üstte nokta yuva `davulUstu` (kabul: yatakYastigi, kup1, kup2). Kök kimlik `davul`.
**B1_Davul.cs:** tetikleyici yok (dokunma ışınını kesmesin); bölüm boyunca 0,2 sn'de bir çocuğun uzaklığına bakar; çocuk davulun 0,7 m yakınında durunca bir kez çalar: yastık varsa üç boğuk "pof" (kısık Birak sesi, yastık basılır, tüy), küp varsa küp zıplar ve takırdar, boşsa üç "GÜM" (CarpmaPlastik pes perde, davul sarsılır). Sonucu bölüm verisi belirler; bileşen yalnız his verir. Update yok.

## Yerleşim (Çocuk odası)
Halının ortasında davul; solunda uyuyan kedi (burnu davula dönük). Arkada kedi kulesi ve sandalye, sağda yatak (yastık + ayıcık), önde komodin (lamba, yumak). İki küp yerde. Çocuk ön sağdan (1,5; -1,6) gelir.

## Altı eksen
- **Core Gameplay:** hedef taşınamaz; çözüm hedefi "zararsız kılmak". Sv03 alışkanlığı (yumak) bilinçli tuzak.
- **Game Feel:** pof pof: yastık basılıp kabarır, tüy uçar; GÜM: davul sarsılır, kedi kabarır, ekran sarsılır.
- **Level Design:** yastık (yatak) ile davul (halı) arası kısa ama çocuğun yolunun öbür yanında; kedi davulun dibinde, gerilim yakın.
- **Game UX:** davul simgesi balonda; davulun üstünde sarı işaret; plan yazısı başarıdan önce "pof pof" der.
- **Audio Design:** davul sesleri davuldan 3B; GÜM 22 m'den duyulur, pof yalnız 5 m (fısıltı gibi).
- **Polish:** yastık geri alınırsa plan geri döner; küp geri alınırsa bekleyen kaza düşer; davul bir kez çalar.
