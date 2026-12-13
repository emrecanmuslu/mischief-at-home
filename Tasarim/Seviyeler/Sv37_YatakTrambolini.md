# Sv37: Çocuk odası, "Yatak Trambolini"

- **Tür:** Zincirleme, 2 halka. **Zorluk:** Z6. **Fiil:** F1 + F5. **Gece.**
- **Kod:** `SahneKurucu.Dunya1_B5.cs` (`Sv37`).
- **Prefab:** `Esya/B5_InisYeri` (yatağın yanındaki iniş yeri).

## Güdü
Yatak trambolin oldu: hop hop. Yatağın başındaki komodinde masa lambası var, yatağın yanı sert zemin.

## Zincir (her halka yeni 20 sn ağır çekim)
1. **Lamba.** Masa lambasını kaldır: kule tepesi (`kule`), yüksek ya da kapalı dolap (`dolapKapali`).
2. **İniş.** Hoplarken yere inecek: yatağın yastığını iniş yerine (`inisYeri`) koy. Pof! Yorulur, esner, yatar: **başarı**.

Yastık önce konursa doğru ama erken (çocuk şaşırır, lamba planı sürer); 2. halkada hafızadan hemen geçer.

## Gizli çözüm
Kapaklı dolabın üstündeki ayıcığı çocuğa ver (her halkada): sarılıp yatar.

## Yanlış hamleler

| Hamle | Kaza | Metin |
|---|---|---|
| Süre dolar (1) | `lambaDustu` | Hop, hop, hop! Üçüncü hopta lamba komodinden uçtu: çat! |
| Lambayı yatağa koymak | `lambaYatak` | Lamba da yatakta hopladı: bir hop yukarı, bir hop yere, çat! |
| Lambayı yere / alçağa / halıya / dolap üstüne / açık dolaba | `lambaYer` | Yataktan hoplayıp tam yerdeki lambanın yanına indi: çat! |
| Lambayı vermek | `lambaVer` (hemen) | Lambayla hop hop: disko topu gibi döndü, sonra çat! |
| Süre dolar (2) | `popo` | Son hopta yere indi: popo üstü pat! Ağlamadı ama uyku kaçtı. |
| Yastığı vermek | `yastikSavasi` (hemen) | Yastığı kaptı: trambolinde yastık savaşı, tüyler kar gibi! |
| Lamba kırılır | `kirildi` | Çat! Masa lambası paramparça. |

## Eşya × yer (1. halka)

| lamba → | kule / yuksek / dolapKapali | yatak | yer / alcak / hali / dolap / dolapIci | cocuk |
|---|---|---|---|---|
| sonuç | → inis | kaza lambaYatak | kaza lambaYer | kaza (hemen) |

## Altı eksen
- **Core Gameplay:** Bölümün iki fiilinin birleşimi (kaldır + yumuşat), sıra önemli; erken yastık cezasız.
- **Game Feel:** Her halkada yeni ağır çekim; lamba fırlar, kırılır.
- **Level Design:** Komodin yatağın başında (lamba gerçekten tehlikede), kule hemen yanında, iniş yeri yatağın sol yanında.
- **Game UX:** Plan yazısı ikinci tehlikeyi söyler ("popo tehlikede"). İniş yeri ipucunda sarı.
- **Audio Design:** Lamba kırılma (seramik), yastık konma.
- **Polish:** Halı iniş yerinin altına girmeyecek şekilde kaydırıldı (iç içe geçme yok).
