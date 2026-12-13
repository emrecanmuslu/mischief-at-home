# Sv33: Çocuk odası, "Yastık Adası"

- **Tür:** Sıralı, tek plan + iki doğru yol. **Zorluk:** Z5. **Fiil:** F5 (zararsız kıl). **Gece.**
- **Kod:** `SahneKurucu.Dunya1_B5.cs` (`Sv33`).
- **Bileşen:** `Dunya/Seviye/B5_Toplayici.cs` (küp sayacı). Yeni prefablar: `Esya/B5_InisYeri`, `Esya/B5_KupToplayici`, `Mobilya/B5_OyuncakSepeti`.

## Güdü
"Yer lav oldu!" Çocuk yatağa çıkıp halıdaki üç küp adasına atlayacak. Küp kayar, popo üstü pat. Çocuk yatağın kenarına yürür (20 sn ağır çekim).

## Çözüm
- **Yol 1:** Yatağın yastığını yatağın sol yanındaki iniş yerine (`inisYeri`) koy. Çocuk oraya "pof" diye atlar: **başarı**.
- **Yol 2:** Üç küpü de topla: hasır sepet (`oyuncakSepeti`), kule tepesi (`kule`) ya da yüksek. `B5_Toplayici` üçü de toplanınca "Dokunuldu kupler → toplandi" yayınlar; çocuk esneyip yatağa gider: **başarı**.

## Gizli çözüm
Kedi kulesinin alt katındaki ayıcığı iniş yerine koy: can simidi ayı, yumuşak iniş.

## Yanlış hamleler

| Hamle | Kaza | Metin |
|---|---|---|
| Süre dolar | `ada` | Yataktan küp adasına atladı: ada kaydı, popo üstü pat! |
| Küpü iniş yerine koymak | `kupInis` | Tam iniş yerinde küp: ayak küpe, küp kaçtı, çocuk halıda! |
| Küpü yatağa koymak | `kupYatak` | Yataktaki küp tramplen oldu: küp tavana, çocuk yorganın altına! |
| Yastığı çocuğa vermek | `yastikSavasi` (hemen) | Yastığı kaptı: yastık savaşı! Oda kuş tüyü kar küresi oldu. |
| Küpü çocuğa vermek | – | Çocuk istemez, fırlatır. |

## Eşya × yer

| eşya → | inisYeri | oyuncakSepeti / kule / yuksek | yatak | cocuk |
|---|---|---|---|---|
| yatakYastigi | → pof (başarı) | – | – | kaza (hemen) |
| ayi | → pof (gizli) | – | – | reddeder |
| kup1..3 | kaza kupInis | üçü de → uyku | kaza kupYatak | reddeder |

## Altı eksen
- **Core Gameplay:** İki doğru yol: hızlı tek hamle (yastık) ya da üç hamlelik toplama. Risk ödül: toplama uzun sürer, ağır çekimde yetişmeyebilir.
- **Game Feel:** Son küp sepete girince ışıltı ve zerre. Pof inişte çocuk kıkırdar.
- **Level Design:** Küpler yataktan halıya basamak gibi dizilir (oyun alanı okunur). Sepet karşı köşede, kule arkada: toplamak yürüyüş ister.
- **Game UX:** İpucu yastığı ve iniş yerini (sarı işaret) gösterir. Görev balonunda küp simgesi (`b5Kup`).
- **Audio Design:** Küp çarpma sesleri (3B), toplama ışıltısı, yastık konma sesi.
- **Polish:** İniş yeri yatağın kenarına değmez (iç içe geçme yok). Sepete yalnız küpler sayılır; biri çıkarılırsa "dagildi" yayınlanır.
