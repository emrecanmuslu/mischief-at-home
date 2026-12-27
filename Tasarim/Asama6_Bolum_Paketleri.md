# Aşama 6 — Dünya 2/3 Bölüm Paketleri (80 seviye, 8 paket × 10)

> 2026-12-19 · Entegrasyon Aşama 6 bölüm 1'in çıktısı. Mekanikler, odalar, eşya prefabları, kaza izleri ve dünya altyapısı hazır; seviyeler bu belgedeki paketlerle **10'arlı** eklenir. Ayrıntılı sahne şartnamesi: `Dunya2_40Bolum_Plani.md` §6 ve `Dunya3_40Bolum_Plani.md` §6 (oda, kamera, yerleşim, akış, kaza, gizli çözüm). Bu belge sıra, kapsam ve veri yolunu verir.
>
> 2026-12-20 Revize 6: belge bölümlere göre güncellendi (kuşbakışı denetimi). Paketlerin altındaki "Revize 6" satırları §6 şartnamesinden ayrılan gerçek akışı ve gizli eşyayı yazar (kaynak `LevelDesign_Rapor/tum_bolumler.json`); çelişirse onlar geçerlidir.

## 1. Seviye verisi nasıl eklenir

1. **Dosya:** her seviye bir JSON: `Assets/_Oyun/SeviyeMetinleri/<Dosya>.json` (biçim `Kod/Editor/SeviyeMetni.cs`; en kolayı benzer bir Dünya 1 seviyesini kopyalamak). Varlık bağlantıları `"@Assets/…yol"` (alt varlık `"@yol#ad:Tür"`): oda `@Assets/_Oyun/Prefablar/Oda/EbeveynOdasi.prefab`, eşya `@Assets/_Oyun/Prefablar/Esya/D2_ElPompasi.prefab` …
2. **Mekanik ayarı seviyede, prefab kopyası yok:** yerleşimin `durum` alanı `anahtar=deger;…` (`IBaslangicDurumu`):
   - `PopUpTetik`: `mod=Pompa;olayEsya=minder;etkiKimlik=minder;bant=0.72,0.90` · Fermuar `ac=1;sessiz=1;sikisik=1` · Vida `yon=-1|1` · Kablo `dogru=1;renk=kirmizi,mavi,sari;simge=muzik,tv,balik;tohum=3` · BuharSil `ipucu=gulen|pati|kadran;ipucuAci=135;tam=1` · TahtaCiz `hedefler=sandik,pencere,dolap;okEski=0` · Frekans `hedef=0.78;gizli=0.22;tuzak=0.5` · DengeKule `sure=3.5;salinim=1` · DengeLabirent `tohum=2;bilye=1`.
   - `olayYer` boş/`tamam` bırakılırsa varsayılan olaylar yayınlanır: `sisirildi/patladi`, `fermuarKapali|fermuarAcik`, `vidaAcildi|vidaSikildi`, `kabloCekildi/yanlisFis`, `buharSilindi` (`buharTamSilindi`), `okSandik|okPencere|okDolap`, `frekansTuttu` (`gizliFrekans`, `yanlisFrekans`), `dengelendi/devrildi`, `labirentBitti`. Dünya bileşenleri: `kokuCekti/kotuKoku`, `yuzdu/bosAkar`, `bulundu/tuzakAcildi`, `yansidi/yanlisAci`, `golgeAcik/kotuGolge`.
   - `SismeEsya` `sisik=1`, `SuKaldirma` `dolu=1`, `DedektorNokta` `hedef=1;acik=1`, `IsikYansima` `kip=golge;dogru=2;tuzak=0`.
   - Kalıcı durumlar (`BolumYoneticisi.KaliciDurum`) ve ipucu adımı tamamlanması bu olayları tanır.
3. **Kaza izi:** `Kaza.iz` alanına tür adı yazılır (ör. `"iz": "BoyaKovasi"`); boşsa kimlikten çıkarılır (Dünya 1 kuralları + Dünya 2/3 eşya kimlikleri).
4. **İçe aktar:** menü `Yaramaz/Seviye metni/Hepsini içe aktar` → `Resources/Bolumler/<ad>.asset` kurulur/güncellenir, `BolumListesi.bolumler` sonuna eklenir. **Sıra önemlidir:** Dünya 1 = 0–39, Dünya 2 = 40–79, Dünya 3 = 80–119; paketler sırayla eklenir.
5. **Harita:** menü `Yaramaz/Entegrasyon/Haritayı yeniden kur (dünyalar)` (açık sahnede yalnız Bölümler ekranı), sahneyi kaydet. Düğümler listeden dizilir; seviyesi gelmeyen bölüm "Yakında…" madalyonu olur.
6. **Metin:** `python -I Araclar/Dil/dil_cikar.py` (artık `SeviyeMetinleri/*.json` içindeki anahtar/turkce çiftlerini de toplar) → İngilizce sütun → 9 dil `Gece_Yapilacaklar.md`'ye.
7. **Denetim:** `SeviyeDenetimi.Denetle()` 0 hata; paketteki her seviye `SeviyeTest.Ac(no)` + `SeviyeTest.Dokun(kimlik)` (ITestCozum) ile bir kez; regresyon yalnız paketin 10 seviyesi.

## 2. Dünya altyapısı (kuruldu)

- `BolumListesi.dunyalar[]` (`Dunya`: ad `Metin`, `ilkGrup`, `grupSayisi`, renk) + `gruplar[]` 15 grup (Dünya 1: 0–4, Dünya 2: 5–9 `harita.b6..b10`, Dünya 3: 10–14 `harita.b11..b15`; her biri 8 seviye). Eski 6. "Yakında" grubu kalktı (yerini Dünya 2 sekmesi aldı).
- **İlerleme tek sayaç** (`kayit.acik`): Dünya 2'nin ilk seviyesi, Dünya 1'in son seviyesi bitince açılır; ayrı kayıt/göç gerekmez. Yıldızlar seviye sırasıyla aynı.
- **Bölümler (harita) ekranı:** albüm rozetinin altında 3 dünya sekmesi (No + ad + kilit rozeti). Her dünyanın ayrı kaydırılan yolu (`HaritaEkrani.dunyaIcerik`). Açılışta en son açık seviyenin dünyası seçilir. Kilitli sekmeye dokunmak: sallanır, uyarı titreşimi, balon "Önce Dünya {0} bitmeli!" / seviyesi yoksa "Bu dünya yakında geliyor!".
- Bölüm geçiş kartpostalı `Resources/Kartpostal/b<grup>_<1..3>` yoksa atlanır (Dünya 2/3 kartpostalları henüz yok).
- `SeviyeTest.Ac` artık listedeki son seviyeye kadar açar.

## 3. Paketler

Kaza izi sütunu öneridir (seviye yazılırken §6 şartnamesine göre kesinleşir); *(yeni)* olanlar Aşama 6'da eklenen 8 tür (model `Resources/Karakter/KazaIzi/Kaza_D2_*/Kaza_D3_*`).

### Paket 1 · Dünya 2 · Seviye 41–50 — ✅ 2026-12-19

> Yapıldı: üretici `Araclar/Seviye/d2_paket1.py` (+ `d2_ortak.py`, `d2_uret.py`); denetim 0/0, regresyon 10/10. Sapmalar: 47 hedefi yumurta yerine masadaki porselen vazo (yumurta modeli yok); 44 rüzgâr çanı ütü masasında (rafın tepesi kameradan kör), vana arka duvarda; 50 atıcı yatak divan (`Yatak`).
> **Sapmalar tamamlandı (2026-12-20):** 47 hedef artık yumurtalıkta gerçek yumurta (`D2_Yumurta`, kırılgan; kimlik `yumurta`). 44 ve 50 tasarım gereği kaldı.
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** **45** zil adımı, tuzak sürgü ve bedelli perde yok: tek adım KAM 2'de yemi kuş yemliğine dök → kuş sesleri, çocuk gemiyi bırakıp kanepe/pencereye koşar; gizli = koltuktaki ayıcığı ver ("kaptan oyunu"). Gizli eşyalar: 46 müzik kutusu (muşamba yerine), 47 elma (plastik yumurta yerine), 48 güneş gözlüğü (tarak seti yerine), 49 güneş gözlüğü (güneş şapkası yerine).

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 41 | ``D2_41_SismeYatak`` | Ebeveyn A · T9 | — | **YENİ:** Pompa Pop-up (`Pompa`) | `PatlakSimit` *(yeni)* |
| 42 | ``D2_42_BalkonSepeti`` | Balkon A · T10 | — | **REMİKS:** Makas Pop-up (`Kes`) + Balon | `Hediye` |
| 43 | ``D2_43_TatilValizi`` | Ebeveyn B (L) · T13 | — | **YENİ:** Fermuar Pop-up (`Fermuar`) + Kilit | `Bant` *(yeni)* |
| 44 | ``D2_44_KilerRuzgar`` | Çamaşır odası (Banyo) A · T11 | — | **REMİKS (2026-12-27):** köpük taşıran çamaşır makinesi → duvar vanası (vana kolu) → yerdeki köpük gölüne saç kurutma (`Ufleyici`; makine çalışırken tutarsan köpük savrulur = tuzak); gizli: köpük balonu asası | `Pudra` |
| 45 | ``D2_45_BalkonZili`` | Salon ↔ Balkon (`KAM 1↔2`) · T15 | — | **YENİ:** İki Oda Senkronu (`KAM 1↔2`). Bitiş (2026-12-27): oyuncu balkon masasındaki yem kabını korkuluğa takılı açık yemliğe döker, iki serçe konup gagalar; çocuk kapıdan balkona çıkıp korkulukta kuşları izlerken kazanılır (KAM 2 açısı değişmedi) | `Kirilma` |
| 46 | ``D2_46_VidaliRobot`` | Çatı/Garaj A · T12 | — | **YENİ:** Vida Pop-up (`Vida`) + Pil; pil takılınca robot uyanıp tezgâhtan hoplar, çocuğa doğru yürür (2026-12-27) | `BoyaKovasi` *(yeni)* |
| 47 | ``D2_47_KurabiyeKoku`` | Mutfak B (Ada) · T14 | — | **YENİ:** Görünür Koku Bulutu (`KokuBulutu`). Akış (2026-12-27): yumurta buzdolabına → çocuk una yönelir → kurabiye tepsisi kapalı taşınır vantilatörün yanına (ya da vantilatör tepsinin yanına): vantilatör açılır, çocuğa döner, kokuyu savurur ya da un buzdolabı üstüne/dolaba kaldırılır (pasta iptal); soğan tuzak (hapşırık) | `Un` |
| 48F | ``D2_48_MakyajFinal`` | Ebeveyn A · T9 | F | **FİNAL:** Fermuar + Pompa + Vida; gardırobun üstünde şapka kulesi (2026-12-27) | `Sapka` *(yeni, 2026-12-27; eskiden `Bant`)* |
| 49 | ``D2_49_SismeHavuz`` | Balkon A · T10 | — | Pompa + Hortum (`Hortum`; 2026-12-27'den beri hortum makaradan çekilir, su ucundan çıkar; makara açılış kadrajında, arka duvar dibinde (0,7; 1,3)) | `PatlakSimit` *(yeni)* |
| 50 | ``D2_50_CatiBonus`` | Çatı/Garaj A · T14 | **BONUS #1** | **REMİKS:** Sepetle Yakalama — Balonlu (2026-12-27: ördek ve ayı S42 balonuyla yükselip yana kayar; balona dokun → patlar, oyuncak hızla düşer; patlatılmazsa tavana kaçar → kaza) | `Kirilma` (vazo) · `Ter` (balon kaçtı) |
### Paket 2 · Dünya 2 · Seviye 51–60 — ✅ 2026-12-19

> Yapıldı: `Araclar/Seviye/d2_paket2.py`; denetim 0/0, regresyon 10/10. Sapmalar: 51 kadran çamaşır makinesinin çocuk kilidi (kilitli dolap modeli yok); 52 müzik kulesi yerine radyo, sigorta bedeli yok; 53 dolum sulama kabı yerine bardak + su sebili (musluk yuvası yalnız bardak alır); 54 kiler KAM 2 yan odada (mutfak KAM 1); 56 ikinci plan yalnız Buhar Sil (kadranlı dolap yok); 57 fermuar spor çantası yerine annenin çantası, makas konsolda; 58 üç tekerli bisiklet yerine şişme minder, dar yeşil bant; 60 kayıtta kedi ütü etiketi yerine kurmalı arabayı saklar.
> **Sapmalar tamamlandı (2026-12-20):** 52 bedelli ana şalter eklendi (`SigortaKutusu`, `Dokunuldu salter kapali` → karartır, Temiz ev yıldızı gider). Kalanlar (51 kadran, 52 radyo, 53 bardak, 54, 56, 57, 58, 60) mevcut modellerle oynanışı bozmadığı için bilinçli bırakıldı.
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** gizli eşyalar: 52 kumanda (çizgi film açar), 53 fırıldak (kelebek yerine), 56 kurmalı araba (oyuncak çekiç yerine), 57 sihirbaz şapkası (şemsiye yerine), 58 top (alçak kuş yemliği yerine), 59 şapkayı çocuğa ver (korsan şapkasını sandığa koymak yerine), 60 gizli yok (oyuncak ütü yok).

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 51 | ``D2_51_BuharliAyna`` | Banyo A · T13 | — | **YENİ:** Buhar Silme (`BuharSil`) + Kadran | `Buhar` |
| 52 | ``D2_52_DolasikKablo`` | Salon A · T15 | — | **YENİ:** Dolaşık Kablo (`Kablo`) | `Kablo` *(yeni)* |
| 53 | ``D2_53_BalkonCicek`` | Balkon B · T10 | **TERS GÜN #1** | Yardım: Makas (`Kes`) + Dolum (`Dolum`) | `Su` |
| 54 | ``D2_54_KilerRecel`` | Kiler ↔ Mutfak (`KAM 1↔2`) · T11 | — | `KAM 1↔2` + Koku Bulutu | `Krema` |
| 55 | ``D2_55_RecelPanik`` | Mutfak A · T14 | **DELİLLERİ KARART 20s** | Robot Süpürge + Yüz Sil + Buhar/İz Sil | `Krema` |
| 56F | ``D2_56_AtolyeFinal`` | Çatı/Garaj B · T12 | F | **FİNAL:** Kablo + BuharSil + Pompa | `BoyaKovasi` *(yeni)* |
| 57 | ``D2_57_KapiBalon`` | Koridor A · T15 | — | Fermuar + Makas (`Kes`) | `Bant` *(yeni)* |
| 58 | ``D2_58_BisikletPompa`` | Balkon A · T10 | — | Pompa Remiksi | `PatlakSimit` *(yeni)* |
| 59 | ``D2_59_HazineOku`` | Çocuk Odası B · T14 | — | **YENİ:** Tahta Ok Değiştirme (`TahtaCiz`) | `Cizim` |
| 60 | ``D2_60_UtuFisi`` | Kiler (Mutfak C) · T11 | — | Kayıt Geri Sar + Kablo | `Kablo` *(yeni)* |
### Paket 3 · Dünya 2 · Seviye 61–70 — ✅ 2026-12-19

> Yapıldı: `Araclar/Seviye/d2_paket3.py`; denetim 0/0, regresyon 10/10. Sapmalar: 61 lavanta gizli değil ikinci adım (süpürge + koku); 62 pompa yolu şişme minderle (top şişmez); 63 akıllı saat yerine eski radyonun kadranı; 64 gizli limonata = bardağı sebilden doldurmak; 65 parfüm çantada, adım fermuarı kapatmak; 66 kilit kilitlemez açar: anahtar oyuncak sandığını açar, çocuk oyuncaklarına döner; 67 kamyon = kurmalı araba, delikliyken yıkamak kaza; 68 vida tornavidayla, priz ön koşullu; 69 sırası vana → bant → sepete sakla → arama; 70 uçak yerine babanın eski robotu, Tahta Çiz adımı yok.
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** **68** bedelli şalter yok (sigorta kutusu konmadı): tornavidayla priz kutusunun vidasını sök → vantilatör fişini çek (yanlış fiş kaza) → çocuk defterine çizer. **64** çarşaf balkondaki çamaşır ipinde asılı (ip ayrıca ekleniyor); makasla ip kesilince çarşaf sepete iner. Gizli eşyalar: 61 uyku maskesi (lavanta ikinci adım), 66 yumak (pilli piyano yerine), 67 top (sünger yerine), 68 boya kalemleri, 69 elma (kuru üzüm yerine), 70 pilot gözlüğü (pilot şapkası yerine).

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 61 | ``D2_61_SimSupurge`` | Ebeveyn B · T13 | — | Robot Süpürge + Koku Bulutu | `Toz` |
| 62 | ``D2_62_BalkonBonus`` | Balkon A · T10 | **BONUS #2** | Çoklu Doğru: Saç Kurutma / Hortum / Pompa | `Su` |
| 63 | ``D2_63_DusAlarm`` | Banyo ↔ Ebeveyn (`KAM 1↔2`) · T13 | — | BuharSil + `KAM 1↔2` + Kadran | `Buhar` |
| 64F | ``D2_64_FirtinaFinal`` | Balkon B · T15 | F | **FİNAL:** Makas + Pompa + Fermuar | `PatlakSimit` *(yeni)* |
| 65 | ``D2_65_LavantaParfum`` | Ebeveyn A · T13 | — | Yanıltıcı Balon + Koku + Fermuar | `Pudra` |
| 66 | ``D2_66_CatiGramofon`` | Çatı/Garaj A · T12 | — | BuharSil + Kayıt Geri Sar | `Toz` |
| 67 | ``D2_67_GarajYikama`` | Bahçe C · T10 | — | Koli Bandı + Bahçe Hortumu | `Camur` |
| 68 | ``D2_68_VantilatorFis`` | Salon B · T14 | — | Vida + Dolaşık Kablo | `Kablo` *(yeni)* |
| 69 | ``D2_69_FindikEzmesi`` | Kiler (Mutfak D) · T11 | — | Sakla-Ara + Bant + Vana | `Krema` |
| 70 | ``D2_70_TamirHediye`` | Çatı/Garaj A · T12 | **TERS GÜN #2** | Yardım: Vida + Fermuar + TahtaCiz | `Ter` |
### Paket 4 · Dünya 2 · Seviye 71–80 — ✅ 2026-12-19

> Yapıldı: `Araclar/Seviye/d2_paket4.py`; denetim 0/0, regresyon 10/10. Sapmalar: 71 sürgü yerine açık çatı kapağı (B4_Pencere, `acik=1`; DokunEsya artık durumla açık başlayabilir), tren/peluş top yolu ve zilli süs yok (gizli = yumak); 72 pikap fişi üçlü prizde, teleskop yerine top gizlisi; 73 anahtarlık yerine yalnız ördek, gizli = müzik kutusu ninnisi, valiz sessiz fermuar; 74 gizli = fosforlu ay yastığı, ışıklı balon şeker sepeti; 75 gizli bant yok, elma; kupa vantilatöre (KokuBulutu artık `iyi=`/`kotu=` durumu alır); 76 TV/kumanda ve Koşul Birleştir yok: süpürge + battaniye (örtü kanepeye serilir, `hedef=kanepe`), sıra serbest; 77 önce makine kapağı + kadran, sonra KAM 2 fişi, sigorta bedeli yok; 78 baba yan odada (KAM 2) yatakta, diş macunu yerine tıraş köpüğü, yıldızlı fırça yerine sabun, projektör gizlisi yok; 79 gizli = kar küresi; 80 pelerin/kaçış/zıplama aşamaları valiz → (kayıt + buğulu cam + balkon kilidi) → pompa + lavanta, pil/projeksiyon saati gizlisi yok. Ortak: Banyo kamera adı D1 ile aynı (`BANYO · KAM 3`).
> **Sapmalar tamamlandı (2026-12-20):** 76 açık TV (`tvAcik`) + pilli kumanda (TV açıkken dokunuş kapatır: `Dokunuldu kumanda tvKapatti`) ve Koşul Birleştir (TV + süpürge + battaniye, sıra serbest); 77 bedelli ana şalter (KAM 2, karartır); 78 tıraş köpüğü/sabun yerine diş macunu (`D2_DisMacunu`, kimlik `macun`) + yıldızlı diş fırçası (`D2_DisFircasi`, `firca`); 80 gizli = pili projeksiyon saatine tak (`D2_ProjeksiyonSaati`, yuva `saatPil`, tavana yıldız yansır), 3. aşamada. 71 açık çatı kapağıyla kaldı (sürgü/tren gerekmedi).
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** 77 gizli = terliği ver (makine yerine yatağa); şartnamede gizli yoktu.

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 71 | ``D2_71_CatiMerdiven`` | Koridor ↔ Çatı (`KAM 1↔2`) · T15 | — | `KAM 1↔2` + Sürgü / Oyuncak Tren | `BoyaKovasi` *(yeni)* |
| 72F | ``D2_72_HazineFinal`` | Çatı/Garaj B · T12 | F | **FİNAL:** TahtaCiz + Kablo + Pompa | `Kablo` *(yeni)* |
| 73 | ``D2_73_GeceEbeveyn`` | Ebeveyn A · T16 (GECE) | IR GECE | Gürültü Barı + Sessiz Fermuar | `Corap` |
| 74 | ``D2_74_YildizBalkon`` | Balkon A · T16 (GECE) | IR KARANLIK | Gezdirilen Fener + Makas | `Kirilma` |
| 75 | ``D2_75_TarcinSutu`` | Mutfak B · T16 (GECE) | IR GECE | Sıvı Dolum + Koku Bulutu | `Dondurma` *(yeni)* |
| 76 | ``D2_76_GeceMisir`` | Salon A · T16 (GECE) | **DELİLLERİ KARART 22s** | TV + Robot Süpürge + Battaniye | `Toz` |
| 77 | ``D2_77_GeceCamasir`` | Kiler ↔ Banyo (`KAM 1↔2`) · T16 | IR GECE | `KAM 1↔2` + Kadran + Kablo | `Kablo` *(yeni)* |
| 78 | ``D2_78_GeceBuhar`` | Banyo D · T16 (GECE) | IR GECE | BuharSil + Gürültü Barı | `Buhar` |
| 79 | ``D2_79_KaranlikCati`` | Çatı/Garaj B · T16 (GECE) | IR KARANLIK | Fener + Vida + Kablo | `Kablo` *(yeni)* |
| 80F | ``D2_80_BuyukFinal`` | Ebeveyn ↔ Balkon (`KAM 1↔2`) · T16 | **DÜNYA 2 FİNALİ** | Fermuar + Gürültü + Geri Sar + BuharSil + Pompa + Koku | `PatlakSimit` *(yeni)* |
### Paket 5 · Dünya 3 · Seviye 81–90 — ✅ 2026-12-19

> Yapıldı: üretici `Araclar/Seviye/d3_paket5.py` (+ `d3_ortak.py`: yazlık temaları T17–T24, yazlık oda/kamera adları, yan oda dekoru; `d3_uret.py`); denetim 0/0, regresyon 10/10. Altyapı: `DedektorNokta` durumu `icindeki=`, `SuKaldirma` durumu `yuzen=/tipa=/musluk=`, `PopUpTetik` durumu `cikar=` (başarıda içinden eşya çıkar), `SepetYakala` yok olurken gecikmelerini durdurur; yan oda kabuğuna duvar dekoru (raf, kavanoz, kitap, deniz resmi, askıda hasır şapka + havlu; Dünya 2 yan odalarına da geçer). Sapmalar: 81 dolap yerine banyo kapısı kilidi, kavanoz yok; 82 şemsiyeli pipet yerine hasır şapka gizlisi, sıra serbest; 83 madalyon yerine hazine anahtarı, tarh yerine saksı; 84 hamur topu yerine un paketi; 85 gizli = dantel minderi; 86 su leğeni = kova, denizci şapkası yerine hasır şapka; 87 ayna tuzak açısı yok (öğretici), gizli = top; 88 soğutucu yerine veranda kapısı kilidi, kepçe yerine kürek, buz çubuğu yerine hasır şapka; 89 deniz yıldızı = deniz kabuğu modeli, kolye yerine kova; 90 karpuz/şeftali/kavun yerine elma, reçel kavanozu, deniz kabuğu, bardak, kurabiye.
> **Sapmalar tamamlandı (2026-12-20):** 89 deniz kabuğu yerine gerçek deniz yıldızı (`D3_DenizYildizi`). Öbürleri (81–90) mevcut modellerle bırakıldı.
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** 81 gizli = tekneyi çocuğa ver (kovaya bırakmak yerine).

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 81 | ``D3_81_TipaAnahtar`` | Yazlık Banyo A · T17 | — | **YENİ:** Su Kaldırma (`SuKaldirma`) | `Su` |
| 82 | ``D3_82_LimonataTezgah`` | Veranda A · T22 | — | **REMİKS:** Makas (`Kes`) + Dolum (`Dolum`) | `Dondurma` *(yeni)* |
| 83 | ``D3_83_KumdakiDuduk`` | Plaj Avlu A · T23 | — | **YENİ:** Oyuncak Dedektör (`Dedektor`) | `YosunYengec` *(yeni)* |
| 84 | ``D3_84_BuyukanneRadyo`` | Büyükanne Mutfağı A · T19 | — | **YENİ:** Radyo Frekansı (`Frekans`) | `Ter` |
| 85 | ``D3_85_FincanKulesi`` | Yazlık Salon A · T18 | — | **YENİ:** Hibrit Kule Dengesi (`DengePopUp`) | `Fincan` *(yeni)* |
| 86 | ``D3_86_RanzaYelkenli`` | Misafir Odası A · T20 | — | **REMİKS:** Fermuar + Saç Kurutma (`Ufleyici`) | `Bant` *(yeni)* |
| 87 | ``D3_87_GunesAynasi`` | Yazlık Salon B · T18 | — | **YENİ:** Ayna Yansıması (`IsikYansima`) | `Kedi` |
| 88F | ``D3_88_IlkGunFinal`` | Veranda B · T22 | F | **FİNAL:** Su Kaldırma + Dedektör + Frekans | `KumKovasi` *(yeni)* |
| 89 | ``D3_89_DarBoruYildiz`` | Plaj Avlu A · T23 | — | Su Kaldırma + Bahçe Hortumu | `Su` |
| 90 | ``D3_90_MeyveBonus`` | Veranda A · T22 | **BONUS #1** | **REMİKS:** Sepetle Yakalama (`SepetYakala`) | `Kitap` |
### Paket 6 · Dünya 3 · Seviye 91–100 — ✅ 2026-12-19

> Yapıldı: `Araclar/Seviye/d3_paket6.py`; denetim 0/0, regresyon 10/10. Altyapı: `DedektorNokta` taşınamayan içindekini (ör. şeffaf kumbara) de saklayıp açınca gösterir; `IsikYansima` gölge salınımı ayrı sonsuz tween (dizide sonsuz döngü hatası giderildi); `KameraDegistirici` açık hava odasında (veranda, plaj avlu) KAM 2'ye geçince aradaki `Manzara_Sag` resmini gizler (onay görüntüsü de). Sapmalar: 92 hediye kutuları = yaylı palyaço kutuları, ödül oyuncak sandığından; 93 börek = sallanan tepsi (fincan kulesi modeli); 94 kale tepesi = kum havuzu, gizli = simit şişirmek; 96 gramofon yerine eski radyo; 97 gizli yok; 98 kayıttaki saklanan yer sarı çizme; 99 kedi önce yumağa (fanus ön koşulu); 100 çiçek saksıları hortum hedefi.
> **Sapmalar tamamlandı (2026-12-20):** 96 radyo yerine gramofon (`D3_Gramofon`, Frekans penceresi = plak seçimi; kimlik `radyo` korunur); 97 gizli = şapkalı oyuncak dinozoru lambanın önüne koy (`D3_OyuncakDinozor`, gölge `Golge_Dinozor`).
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** **98** anahtar askısı adımı ve şnorkel yok: kayıtta kedi anahtarı sarı çizmeye düşürür → çizmeye dokun, anahtarı kapı kilidine tak → plaj çantasının fermuarını kapat; gizli = ördeği ver (şnorkel + palet yerine). Gizli eşyalar: 91 küp (plastik paralar yerine), 92 müzik kutusu (kayıt-geri-sar yerine), 93 kurabiye (poğaça yerine), 95 Kaptan Kedi (aşçı şapkası yerine), 96 top ya da gramofonda gizli vals plağı (keçe düğmeler yerine), 99 ördek (kurmalı balık yerine), 100 kurabiye (parti düdüğü yerine).

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 91 | ``D3_91_KumbaraLabirent`` | Misafir Odası B · T20 | — | **YENİ:** 2B Labirent Kutu (`DengePopUp`) | `Kirilma` |
| 92 | ``D3_92_DortHediye`` | Yazlık Salon A · T18 | — | Dedektör + Yaylı Palyaço (gizli: müzik kutusu) | `YosunYengec` *(yeni)* |
| 93 | ``D3_93_BorekVeranda`` | Büyük Mutfak ↔ Veranda (`KAM 1↔2`) · T19 | — | `KAM 1↔2` + Denge + Koku Bulutu | `Fincan` *(yeni)* |
| 94 | ``D3_94_KumKalesi`` | Plaj Avlu B · T23 | **TERS GÜN #1** | Yardım: Dedektör + Su/Hortum (+ Pompa) | `KumKovasi` *(yeni)* |
| 95 | ``D3_95_HamurPanik`` | Büyükanne Mutfağı A · T19 | **DELİLLERİ KARART 20s** | Robot Süpürge + Yüz Sil + Cam El İzi Sil | `Un` |
| 96F | ``D3_96_CaySaatiFinal`` | Yazlık Salon B · T18 | F | **FİNAL:** Kule Dengesi + Ayna + Frekans | `Fincan` *(yeni)* |
| 97 | ``D3_97_TavsanGolge`` | Misafir Odası A · T20 | — | **YENİ:** Dev Gölge Tiyatrosu (`IsikYansima`) | `Ter` |
| 98 | ``D3_98_PlajCantasi`` | Yazlık Antre A · T21 | — | Kayıt Geri Sar + Fermuar | `Bant` *(yeni)* |
| 99 | ``D3_99_SallananFanus`` | Yazlık Salon A · T18 | — | Hayvan Yönlendirme + Kule Dengesi | `Su` |
| 100 | ``D3_100_TelsizYuz`` | Veranda ↔ Mutfak (`KAM 1↔2`) · T22 | **100. SEVİYE!** | `KAM 1↔2` + Telsiz Frekans + Hortum | `Kablo` *(yeni)* |
### Paket 7 · Dünya 3 · Seviye 101–110 — ✅ 2026-12-20

> Yapıldı: `Araclar/Seviye/d3_paket7.py`; denetim 0/0, regresyon 10/10. Sapmalar: 101 küvet = derin kova, kilitli dolap = çekmeceli dolap, tıpa buğulu aynanın arkasından düşer, gizli = tek ördek; 102 dev yatak = şişme havuz, ana şalter (bedel) yok, gizli = güneş gözlüğü; 103 dört kutu = yaylı palyaço kutuları (biri kumbarayı saklar), iniş pisti yerine maket gemi gizlisi; 104 güneş kremi çantası yerine kilitli oyuncak sandığı, kovaya su hortumla; 105 turta = tepsi modeli, bant bariyeri yok; 106 üç yoldan biri yeter (gölge, radyo, fırıldak); 107 vana kolu yerine vana dolabı kilidi (anahtar labirentten), sonra vana kapatılır, gizli = çarşafı sepete atmak; 108 saksılar = veranda yan odasında kum tepecikleri; 109 kuş banyosu = kova, sıra serbest (önce ayna da olur), rüzgâr çanı yok; 110 krema kabı = sebil + bardak, keçe mum yerine kurabiye gizlisi.
> **Sapmalar tamamlandı (2026-12-20):** 101 derin kova yerine gerçek küvet (`D3_Kuvet`: banyo küveti + SuKaldirma, kimlik `kuvet`, gider vana ucunda; dolap arka duvarın ortasına); 102 bedelli ana şalter (karartır).
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** 108 gizli = güneş gözlüğü (oyuncak dürbün yerine).

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 101 | ``D3_101_YuzenKilit`` | Yazlık Banyo A · T17 | — | BuharSil + Su Kaldırma | `Buhar` |
| 102 | ``D3_102_SismeKablo`` | Plaj Avlu A · T23 | — | Dolaşık Kablo + Pompa | `PatlakSimit` *(yeni)* |
| 103 | ``D3_103_YastikDedektor`` | Misafir Odası B · T20 | — | Dedektör + 2B Labirent Kutu | `Kirilma` |
| 104F | ``D3_104_AvluFinal`` | Plaj Avlu B · T23 | F | **FİNAL:** Ayna + Su Kaldırma + Dedektör | `KumKovasi` *(yeni)* |
| 105 | ``D3_105_RecelDenge`` | Büyükanne Mutfağı B · T19 | — | Kule Dengesi + Koku Bulutu | `Krema` |
| 106 | ``D3_106_YazlikBonus`` | Yazlık Salon A · T18 | **BONUS #2** | Çoklu Doğru: Gölge / Frekans / Saç Kurutma | `Ter` |
| 107 | ``D3_107_PlajKutuVana`` | Veranda A · T22 | — | 2B Labirent Kutu + Vana | `Kirilma` |
| 108 | ``D3_108_KumsalKacagi`` | Yazlık Antre ↔ Veranda (`KAM 1↔2`) · T21 | — | `KAM 1↔2` + Dedektör + Fermuar | `YosunYengec` *(yeni)* |
| 109 | ``D3_109_KusBanyosu`` | Plaj Avlu A · T23 | — | Hortum + Ayna Gökkuşağı Yansıması | `Su` |
| 110 | ``D3_110_BuyukannePasta`` | Büyükanne Mutfağı A · T19 | **TERS GÜN #2** | Yardım: Dolum + Kule Dengesi + Frekans | `Dondurma` *(yeni)* |
### Paket 8 · Dünya 3 · Seviye 111–120 — ✅ 2026-12-20

> Yapıldı: `Araclar/Seviye/d3_paket8.py`; denetim 0/0, regresyon 10/10; 81–120 toplu regresyon ve yan oda dekoru nedeniyle 41–80 bir kez daha koşuldu. Sapmalar: 111 küvet = derin kova, ışıklı gemi kazası, sigorta bedeli yok; 112 süs feneri = ışıklı balon sepeti, pikap yerine müzik kutusu; 113 gece lambası = pilsiz fener; 114 davul/çan yerine gıcırtılı ördek, havlu gürültü minderi, gizli = ay yastığı; 115 tırmık = kürek modeli (tırmık gölgesi), ateşböceği yerine ay yastığı; 116 pusula = kurmalı yengeç (ikinci hedef); 117 büyükanne 22 sn; 118 sıcak süt kupası, radyo ninnisi gizli; 119 dolap kadranı = çamaşır makinesi kadranı modeli, kâğıt gemi yerine havlu gizlisi; 120 KAM 1 veranda, KAM 2 yazlık salon, aile albümü (kayıt) gizlisi yok.
> **Sapmalar tamamlandı (2026-12-20):** 111 küvet (`D3_Kuvet`) + bedelli banyo sigortası; 115 kürek yerine gerçek tırmık (`D3_Tirmik`, tırmık gölgesi); 116 kurmalı yengeç yerine pusula (`D3_Pusula`, kimlik `pusula`); 120 gizli = aile albümü (`D3_AileAlbumu`, KAM 2 salonda; 3. aşamada çocuğa ver; kayıt-geri-sar yerine açıkta, final akışı uzamasın diye).
> **Revize 6 (2026-12-20, kuşbakışı denetimi; belge bölüme uyar, bölüm değişmedi):** 111 gizli = ördek (şartnamede yoktu); 117 gizli = Kaptan Kedi (kâse saklayıp battaniye örtmek yerine).

| # | Dosya (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Özel | Mekanik / eşyalar | Kaza izi (`KazaHissi.Tur`) |
|---|---|---|---|---|---|
| 111 | ``D3_111_KuvetKablo`` | Yazlık Banyo D · T17 | — | Dolaşık Kablo + Su Kaldırma | `Kablo` *(yeni)* |
| 112F | ``D3_112_PanayirFinal`` | Veranda B · T22 | F | **FİNAL:** Makas + Denge + Dedektör + Frekans | `Fincan` *(yeni)* |
| 113 | ``D3_113_GeceLabirent`` | Misafir Odası A · T24 (GECE) | IR GECE | 2B Labirent Kutu + Gece Lambası | `Kirilma` |
| 114 | ``D3_114_UyuyanBuyukanne`` | Yazlık Salon A · T24 (GECE) | IR GECE | Gürültü Barı + Ninni Frekansı | `Corap` |
| 115 | ``D3_115_GeceBalina`` | Veranda A · T24 (GECE) | IR KARANLIK | Fener Taraması + Dev Balina Gölgesi | `Ter` |
| 116 | ``D3_116_KaranlikKum`` | Plaj Avlu A · T24 (GECE) | IR KARANLIK | Fener Taraması + Dedektör | `YosunYengec` *(yeni)* |
| 117 | ``D3_117_GeceDondurma`` | Yazlık Salon A · T24 (GECE) | **DELİLLERİ KARART 22s** | Denge + Robot Süpürge + Yüz Sil | `Dondurma` *(yeni)* |
| 118 | ``D3_118_GeceSuKilit`` | Büyük Mutfak ↔ Veranda (`KAM 1↔2`) · T24 | IR GECE | `KAM 1↔2` + Su Kaldırma + Koku Bulutu | `Su` |
| 119 | ``D3_119_GeceDenizalti`` | Yazlık Banyo D · T24 (GECE) | IR GECE | BuharSil + Su Kaldırma + Kadran | `Su` |
| 120F | ``D3_120_TatilFinal`` | Veranda ↔ Salon (`KAM 1↔2`) · T24 | **DÜNYA 3 FİNALİ** | Denge + Dedektör + Su Kaldırma + Gölge + Frekans | `KumKovasi` *(yeni)* |

## 4. Açık noktalar / riskler

- **Bellek:** `BolumListesi` Resources'tan yüklenir ve her `BolumVerisi` oda/eşya prefabına doğrudan bağlıdır; 120 seviyede açılışta bütün dünyaların prefab/dokuları belleğe girebilir. Dünya 2/3 seviyeleri eklenirken oda/eşya bağlantısını Addressables'a (dünya başına grup, ses grubu `Dunya23` gibi) taşımak ve AAB boyutunu ölçmek gerekir (Entegrasyon planı Aşama 6 maddesi).
- Plan §0.2 madde 2'deki `IBaslangicDurumu` genişletmeleri (`SepetYakala`, `GurultuBari`, `KayitGeriSar`, `AkisHedefi`) ilgili paket gelince yapılır (PopUpTetik ve yeni bileşenlerde var).
- Dünya 2/3 bölüm geçiş kartpostalları ve harita bölüm süs/yaması dünya temasına göre ileride.
- **Gece denetimi 2026-12-28 (S50–S120):** tablodaki iz ve nesne adlarının bir kısmı değişti. S86 leğen yerine şişme havuz, S97 `D3_KaktusSaksi`, S58 açık yemlik, S107 çamaşır ipi, S118 ve S120 kilit yerleri değişti; kum tepeciği 3 dokunuşta kazılıyor. Güncel durum ve açık kararlar: `Tasarim/Gece_Denetimi_2026-12-28.md`.
